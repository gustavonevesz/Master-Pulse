using ClosedXML.Excel;
using MasterPulse.Application.Comments;
using MasterPulse.Application.Surveys;
using MasterPulse.Domain.Comments;
using MasterPulse.Infrastructure.Persistence;
using MasterPulse.Infrastructure.Surveys;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit.Abstractions;

namespace MasterPulse.Tests.Integration;

public sealed class ExcelToSqliteIntegrationTests(ITestOutputHelper output)
{
    [Fact]
    public async Task ExcelImport_PersistsUniqueResponsesAndIsIdempotent()
    {
        var excelPath = Path.Combine(Path.GetTempPath(), $"master-pulse-{Guid.NewGuid():N}.xlsx");
        try
        {
            CreateSyntheticWorkbook(excelPath);
            await using var database = await TestDatabase.CreateAsync();
            var source = new ExcelSurveyResponseSource(new ExcelSurveyResponseSourceOptions
            {
                FilePath = excelPath,
                WorksheetName = "Planilha1"
            });
            var repository = new EfSurveyResponseRepository(database.Context);
            var service = new SurveyImportService(source, repository, new CommentClassifier());

            var first = await service.ImportAsync(CancellationToken.None);
            var second = await service.ImportAsync(CancellationToken.None);

            Assert.Equal(3, first.ReadCount);
            Assert.Equal(2, first.ImportedCount);
            Assert.Equal(1, first.DuplicateCount);
            Assert.Equal(0, second.ImportedCount);
            Assert.Equal(3, second.DuplicateCount);
            Assert.Equal(2, await database.Context.SurveyResponses.CountAsync());
            Assert.Equal(1, await database.Context.SurveyResponses.CountAsync(
                response => response.CommentDecision == CommentDecision.Published));
            Assert.Equal(1, await database.Context.SurveyResponses.CountAsync(
                response => response.CommentDecision == CommentDecision.BlockedByScore));
        }
        finally
        {
            DeleteIfExists(excelPath);
        }
    }

    [Fact]
    [Trait("Category", "LocalIntegration")]
    public async Task ConfiguredSampleSpreadsheet_ImportsWithoutDuplicatesOrSensitiveOutput()
    {
        var excelPath = Environment.GetEnvironmentVariable("MASTERPULSE_SAMPLE_XLSX");
        if (string.IsNullOrWhiteSpace(excelPath) || !File.Exists(excelPath))
        {
            output.WriteLine("Amostra local não configurada; validação externa não executada.");
            return;
        }

        var databasePath = Path.Combine(Path.GetTempPath(), $"master-pulse-{Guid.NewGuid():N}.db");
        try
        {
            var options = new DbContextOptionsBuilder<MasterPulseDbContext>()
                .UseSqlite($"Data Source={databasePath}")
                .Options;
            await using var context = new MasterPulseDbContext(options);
            await new DatabaseInitializer(context).InitializeAsync(CancellationToken.None);
            var source = new ExcelSurveyResponseSource(new ExcelSurveyResponseSourceOptions
            {
                FilePath = excelPath,
                WorksheetName = "Planilha1"
            });
            var repository = new EfSurveyResponseRepository(context);
            var service = new SurveyImportService(source, repository, new CommentClassifier());

            var first = await service.ImportAsync(CancellationToken.None);
            var second = await service.ImportAsync(CancellationToken.None);
            var storedCount = await context.SurveyResponses.CountAsync();

            Assert.True(first.ReadCount > 0);
            Assert.Equal(first.ImportedCount, storedCount);
            Assert.Equal(0, second.ImportedCount);
            Assert.Equal(first.ReadCount, second.DuplicateCount);

            output.WriteLine("Linhas válidas lidas: {0}", first.ReadCount);
            output.WriteLine("Respostas importadas: {0}", first.ImportedCount);
            output.WriteLine("Duplicidades internas: {0}", first.DuplicateCount);
            output.WriteLine("Reimportadas na segunda execução: {0}", second.ImportedCount);
            foreach (var decision in first.Decisions.OrderBy(item => item.Key, StringComparer.Ordinal))
                output.WriteLine("Decisão {0}: {1}", decision.Key, decision.Value);
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            DeleteIfExists(databasePath);
            DeleteIfExists(databasePath + "-shm");
            DeleteIfExists(databasePath + "-wal");
        }
    }

    private static void CreateSyntheticWorkbook(string path)
    {
        using var workbook = new XLWorkbook();
        var worksheet = workbook.AddWorksheet("Planilha1");
        for (var index = 0; index < Headers.Length; index++)
            worksheet.Cell(1, index + 1).Value = Headers[index];

        AddRow(worksheet, 2, new DateTime(2026, 6, 16, 8, 56, 11), 10, 10,
            "Equipe excelente e atenciosa.");
        AddRow(worksheet, 3, new DateTime(2026, 6, 16, 8, 56, 11), 10, 10,
            "Equipe excelente e atenciosa.");
        AddRow(worksheet, 4, new DateTime(2026, 6, 17, 9, 0, 0), 7, 10,
            "Equipe excelente.");
        workbook.SaveAs(path);
    }

    private static void AddRow(
        IXLWorksheet worksheet,
        int row,
        DateTime respondedAt,
        int nursingScore,
        int medicalScore,
        string comment)
    {
        worksheet.Cell(row, 1).Value = respondedAt;
        worksheet.Cell(row, 2).Value = "Enfermeira Exemplo";
        worksheet.Cell(row, 3).Value = "Profissional Exemplo";
        worksheet.Cell(row, 4).Value = "Paciente Temporário";
        worksheet.Cell(row, 5).Value = "000";
        worksheet.Cell(row, 6).Value = nursingScore;
        worksheet.Cell(row, 7).Value = medicalScore;
        worksheet.Cell(row, 8).Value = comment;
    }

    private static void DeleteIfExists(string path)
    {
        if (File.Exists(path))
            File.Delete(path);
    }

    private static readonly string[] Headers =
    [
        "Carimbo de data/hora",
        "Enfermeira:",
        "Profissional:",
        "Paciente:",
        "CPF:",
        "Como você avalia o atendimento de enfermagem que acabou de receber?",
        "Como você avalia o atendimento médico que acabou de receber?",
        "Caso queira deixe seu comentário:"
    ];

    private sealed class TestDatabase(SqliteConnection connection, MasterPulseDbContext context) : IAsyncDisposable
    {
        public MasterPulseDbContext Context { get; } = context;

        public static async Task<TestDatabase> CreateAsync()
        {
            var connection = new SqliteConnection("Data Source=:memory:");
            await connection.OpenAsync();
            var options = new DbContextOptionsBuilder<MasterPulseDbContext>()
                .UseSqlite(connection)
                .Options;
            var context = new MasterPulseDbContext(options);
            await new DatabaseInitializer(context).InitializeAsync(CancellationToken.None);
            return new TestDatabase(connection, context);
        }

        public async ValueTask DisposeAsync()
        {
            await Context.DisposeAsync();
            await connection.DisposeAsync();
        }
    }
}
