namespace MasterPulse.Application.Dashboard;

public sealed record PublishedCommentDto(
    Guid SurveyResponseId,
    string Text,
    DateTime RespondedAt,
    string ProfessionalName,
    int NursingScore,
    int MedicalScore);
