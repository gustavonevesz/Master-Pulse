namespace MasterPulse.Application.Dashboard;

public sealed record PublishedCommentDto(
    Guid SurveyResponseId,
    string Text,
    DateTime RespondedAt,
    int NursingScore,
    int MedicalScore);
