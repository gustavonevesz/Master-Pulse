namespace MasterPulse.Infrastructure.Surveys;

public sealed class ExcelSurveyResponseSourceOptions
{
    public required string FilePath { get; init; }
    public string? WorksheetName { get; init; }
}
