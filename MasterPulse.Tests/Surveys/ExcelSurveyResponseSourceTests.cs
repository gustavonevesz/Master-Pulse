using ClosedXML.Excel;
using MasterPulse.Infrastructure.Surveys;

namespace MasterPulse.Tests.Surveys;

public sealed class ExcelSurveyResponseSourceTests : IDisposable
{
    private readonly string _filePath = Path.Combine(Path.GetTempPath(), $"master-pulse-{Guid.NewGuid():N}.xlsx");

    [Fact]
    public async Task GetResponsesAsync_ReadsValidRowsAndIgnoresInvalidOnes()
    {
        CreateWorkbook(worksheet =>
        {
            AddHeaders(worksheet, 1);
            AddValidRow(worksheet, 2, new DateTime(2026, 6, 16, 8, 56, 11), 10, 9,
                "Atendimento excelente e equipe atenciosa.");
            AddHeaders(worksheet, 4);

            worksheet.Cell(5, 1).Value = "data inválida";
            worksheet.Cell(5, 6).Value = 10;
            worksheet.Cell(5, 7).Value = 10;

            worksheet.Cell(6, 1).Value = new DateTime(2026, 6, 17);
            worksheet.Cell(6, 6).Value = "nota inválida";
            worksheet.Cell(6, 7).Value = 10;

            worksheet.Cell(7, 1).Value = new DateTime(2026, 6, 18);
            worksheet.Cell(7, 6).Value = Headers[5];
            worksheet.Cell(7, 7).Value = Headers[6];

            AddValidRow(worksheet, 8, "19/06/2026 09:15:00", "8", "10", null);
        });

        var source = CreateSource();

        var responses = await source.GetResponsesAsync(CancellationToken.None);

        Assert.Collection(responses,
            first =>
            {
                Assert.Equal(2, first.SourceRowNumber);
                Assert.Equal(10, first.NursingScore);
                Assert.Equal(9, first.MedicalScore);
                Assert.Equal("Paciente Temporário", first.PatientName);
                Assert.Equal("123.456.789-00", first.PatientCpf);
            },
            second =>
            {
                Assert.Equal(8, second.SourceRowNumber);
                Assert.Equal(new DateTime(2026, 6, 19, 9, 15, 0), second.RespondedAt);
                Assert.Null(second.Comment);
            });
    }

    [Fact]
    public async Task GetResponsesAsync_UsesConfiguredWorksheet()
    {
        using (var workbook = new XLWorkbook())
        {
            workbook.AddWorksheet("Ignorar");
            var expected = workbook.AddWorksheet("Respostas");
            AddHeaders(expected, 1);
            AddValidRow(expected, 2, new DateTime(2026, 7, 1), 8, 8, "Equipe muito profissional.");
            workbook.SaveAs(_filePath);
        }

        var source = CreateSource("Respostas");

        var response = Assert.Single(await source.GetResponsesAsync(CancellationToken.None));
        Assert.Equal("Equipe muito profissional.", response.Comment);
    }

    [Fact]
    public async Task GetResponsesAsync_ThrowsWhenFileDoesNotExist()
    {
        var source = CreateSource();

        await Assert.ThrowsAsync<FileNotFoundException>(() =>
            source.GetResponsesAsync(CancellationToken.None));
    }

    [Fact]
    public async Task GetResponsesAsync_ThrowsWhenConfiguredWorksheetDoesNotExist()
    {
        CreateWorkbook(worksheet => AddHeaders(worksheet, 1));
        var source = CreateSource("Aba inexistente");

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            source.GetResponsesAsync(CancellationToken.None));
    }

    private ExcelSurveyResponseSource CreateSource(string? worksheetName = "Planilha1") =>
        new(new ExcelSurveyResponseSourceOptions
        {
            FilePath = _filePath,
            WorksheetName = worksheetName
        });

    private void CreateWorkbook(Action<IXLWorksheet> configure)
    {
        using var workbook = new XLWorkbook();
        var worksheet = workbook.AddWorksheet("Planilha1");
        configure(worksheet);
        workbook.SaveAs(_filePath);
    }

    private static void AddHeaders(IXLWorksheet worksheet, int rowNumber)
    {
        for (var index = 0; index < Headers.Length; index++)
            worksheet.Cell(rowNumber, index + 1).Value = Headers[index];
    }

    private static void AddValidRow(
        IXLWorksheet worksheet,
        int rowNumber,
        object date,
        object nursingScore,
        object medicalScore,
        string? comment)
    {
        worksheet.Cell(rowNumber, 1).Value = XLCellValue.FromObject(date);
        worksheet.Cell(rowNumber, 2).Value = "Enfermeira Exemplo";
        worksheet.Cell(rowNumber, 3).Value = "Profissional Exemplo";
        worksheet.Cell(rowNumber, 4).Value = "Paciente Temporário";
        worksheet.Cell(rowNumber, 5).Value = "123.456.789-00";
        worksheet.Cell(rowNumber, 6).Value = XLCellValue.FromObject(nursingScore);
        worksheet.Cell(rowNumber, 7).Value = XLCellValue.FromObject(medicalScore);
        worksheet.Cell(rowNumber, 8).Value = comment ?? string.Empty;
    }

    public void Dispose()
    {
        if (File.Exists(_filePath))
            File.Delete(_filePath);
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
}
