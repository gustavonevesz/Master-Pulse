using System.Globalization;
using ClosedXML.Excel;
using MasterPulse.Application.Surveys;

namespace MasterPulse.Infrastructure.Surveys;

public sealed class ExcelSurveyResponseSource(ExcelSurveyResponseSourceOptions options) : ISurveyResponseSource
{
    private static readonly CultureInfo BrazilianPortuguese = CultureInfo.GetCultureInfo("pt-BR");

    public Task<IReadOnlyCollection<RawSurveyResponse>> GetResponsesAsync(CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(options.FilePath))
            throw new InvalidOperationException("O caminho do arquivo Excel não foi configurado.");

        if (!File.Exists(options.FilePath))
            throw new FileNotFoundException("O arquivo Excel configurado não foi encontrado.", options.FilePath);

        using var workbook = new XLWorkbook(options.FilePath);
        var worksheet = GetWorksheet(workbook);
        var responses = new List<RawSurveyResponse>();
        var lastRow = worksheet.LastRowUsed()?.RowNumber() ?? 0;

        for (var rowNumber = 2; rowNumber <= lastRow; rowNumber++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var row = worksheet.Row(rowNumber);
            if (IsEmpty(row) || IsRepeatedHeader(row))
                continue;

            if (!TryReadDate(row.Cell(1), out var respondedAt) ||
                !TryReadScore(row.Cell(6), out var nursingScore) ||
                !TryReadScore(row.Cell(7), out var medicalScore))
                continue;

            responses.Add(new RawSurveyResponse(
                rowNumber,
                respondedAt,
                ReadText(row.Cell(2)),
                ReadText(row.Cell(3)),
                NullIfEmpty(ReadText(row.Cell(4))),
                NullIfEmpty(ReadText(row.Cell(5))),
                nursingScore,
                medicalScore,
                NullIfEmpty(ReadText(row.Cell(8)))));
        }

        return Task.FromResult<IReadOnlyCollection<RawSurveyResponse>>(responses);
    }

    private IXLWorksheet GetWorksheet(XLWorkbook workbook)
    {
        if (string.IsNullOrWhiteSpace(options.WorksheetName))
            return workbook.Worksheets.First();

        if (!workbook.TryGetWorksheet(options.WorksheetName, out var worksheet))
            throw new InvalidOperationException($"A aba configurada '{options.WorksheetName}' não foi encontrada.");

        return worksheet;
    }

    private static bool IsEmpty(IXLRow row) =>
        Enumerable.Range(1, 8).All(column => row.Cell(column).IsEmpty());

    private static bool IsRepeatedHeader(IXLRow row)
    {
        var timestamp = ReadText(row.Cell(1));
        var nursing = ReadText(row.Cell(6));
        var medical = ReadText(row.Cell(7));

        return timestamp.Contains("Carimbo de data/hora", StringComparison.OrdinalIgnoreCase) ||
               nursing.Contains("Como você avalia", StringComparison.OrdinalIgnoreCase) ||
               medical.Contains("Como você avalia", StringComparison.OrdinalIgnoreCase);
    }

    private static bool TryReadDate(IXLCell cell, out DateTime value)
    {
        if (cell.TryGetValue(out value))
            return value != default;

        var text = ReadText(cell);
        return DateTime.TryParse(text, BrazilianPortuguese, DateTimeStyles.AllowWhiteSpaces, out value) ||
               DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out value);
    }

    private static bool TryReadScore(IXLCell cell, out int value)
    {
        if (cell.TryGetValue(out double numericValue) &&
            numericValue == Math.Truncate(numericValue) &&
            numericValue is >= 0 and <= 10)
        {
            value = (int)numericValue;
            return true;
        }

        return int.TryParse(ReadText(cell), NumberStyles.Integer, CultureInfo.InvariantCulture, out value) &&
               value is >= 0 and <= 10;
    }

    private static string ReadText(IXLCell cell) => cell.GetFormattedString().Trim();

    private static string? NullIfEmpty(string value) => string.IsNullOrWhiteSpace(value) ? null : value;
}
