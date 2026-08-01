namespace MasterPulse.Application.Surveys;

public sealed record SurveyImportResult(
    int ReadCount,
    int ImportedCount,
    int DuplicateCount,
    IReadOnlyDictionary<string, int> Decisions);
