using MasterPulse.Application.Comments;
using MasterPulse.Application.Surveys;
using MasterPulse.Domain.Comments;
using MasterPulse.Domain.Entities;
using MasterPulse.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace MasterPulse.Tests.Persistence;

public sealed class SqlitePersistenceTests
{
    [Fact]
    public async Task Repository_AddsResponsesAndFindsExistingHashes()
    {
        await using var database = await TestDatabase.CreateAsync();
        var repository = new EfSurveyResponseRepository(database.Context);
        var response = CreateResponse("A".PadLeft(64, 'A'));

        await repository.AddRangeAsync([response], CancellationToken.None);
        var hashes = await repository.GetExistingSourceHashesAsync(
            [response.SourceHash, "B".PadLeft(64, 'B')], CancellationToken.None);

        var storedResponses = await repository.GetAllAsync(CancellationToken.None);

        Assert.Contains(response.SourceHash, hashes);
        Assert.Single(hashes);
        Assert.Single(storedResponses);
        Assert.Equal(response.Id, storedResponses.Single().Id);
        Assert.Equal(1, await database.Context.SurveyResponses.CountAsync());
    }

    [Fact]
    public async Task Database_RejectsDuplicateSourceHash()
    {
        await using var database = await TestDatabase.CreateAsync();
        var repository = new EfSurveyResponseRepository(database.Context);
        var sourceHash = new string('C', 64);
        await repository.AddRangeAsync([CreateResponse(sourceHash)], CancellationToken.None);

        await Assert.ThrowsAsync<DbUpdateException>(() =>
            repository.AddRangeAsync([CreateResponse(sourceHash)], CancellationToken.None));
    }

    [Fact]
    public async Task Database_CreatesPatientDisplayNameButNeverCpfColumn()
    {
        await using var database = await TestDatabase.CreateAsync();
        await using var command = database.Connection.CreateCommand();
        command.CommandText = "PRAGMA table_info('SurveyResponses');";
        var columns = new List<string>();
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            columns.Add(reader.GetString(1));

        Assert.Contains("PatientDisplayName", columns);
        Assert.DoesNotContain(columns, column => column.Contains("Cpf", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task Database_EnforcesValidScoreRange()
    {
        await using var database = await TestDatabase.CreateAsync();
        var invalid = CreateResponse(new string('D', 64));
        invalid.NursingScore = 11;

        database.Context.SurveyResponses.Add(invalid);

        await Assert.ThrowsAsync<DbUpdateException>(() =>
            database.Context.SaveChangesAsync());
    }

    [Fact]
    public async Task ImportingSameSourceTwice_DoesNotDuplicateDatabaseRows()
    {
        await using var database = await TestDatabase.CreateAsync();
        var raw = new RawSurveyResponse(
            2,
            new DateTime(2026, 6, 16, 8, 56, 11),
            "Enfermeira Exemplo",
            "Profissional Exemplo",
            "Paciente Temporário",
            "000",
            10,
            10,
            "Equipe excelente e atenciosa.");
        var source = new StubSource([raw]);
        var repository = new EfSurveyResponseRepository(database.Context);
        var service = new SurveyImportService(source, repository, new CommentClassifier());

        var first = await service.ImportAsync(CancellationToken.None);
        var second = await service.ImportAsync(CancellationToken.None);

        Assert.Equal(1, first.ImportedCount);
        Assert.Equal(0, second.ImportedCount);
        Assert.Equal(1, second.DuplicateCount);
        Assert.Equal(1, await database.Context.SurveyResponses.CountAsync());
    }

    private static SurveyResponse CreateResponse(string sourceHash) => new()
    {
        Id = Guid.NewGuid(),
        SourceHash = sourceHash,
        RespondedAt = new DateTime(2026, 6, 16, 8, 56, 11),
        NurseName = "Enfermeira Exemplo",
        ProfessionalName = "Profissional Exemplo",
        PatientDisplayName = "Paciente Exemplo",
        NursingScore = 10,
        MedicalScore = 10,
        OriginalComment = "Equipe excelente.",
        NormalizedComment = "equipe excelente",
        CommentDecision = CommentDecision.Published,
        DecisionReason = "all_publication_rules_passed",
        ImportedAt = new DateTime(2026, 8, 1)
    };

    private sealed class StubSource(IReadOnlyCollection<RawSurveyResponse> responses) : ISurveyResponseSource
    {
        public Task<IReadOnlyCollection<RawSurveyResponse>> GetResponsesAsync(CancellationToken cancellationToken) =>
            Task.FromResult(responses);
    }

    private sealed class TestDatabase(SqliteConnection connection, MasterPulseDbContext context) : IAsyncDisposable
    {
        public SqliteConnection Connection { get; } = connection;
        public MasterPulseDbContext Context { get; } = context;

        public static async Task<TestDatabase> CreateAsync()
        {
            var connection = new SqliteConnection("Data Source=:memory:");
            await connection.OpenAsync();
            var options = new DbContextOptionsBuilder<MasterPulseDbContext>()
                .UseSqlite(connection)
                .Options;
            var context = new MasterPulseDbContext(options);
            await context.Database.EnsureCreatedAsync();
            return new TestDatabase(connection, context);
        }

        public async ValueTask DisposeAsync()
        {
            await Context.DisposeAsync();
            await Connection.DisposeAsync();
        }
    }
}
