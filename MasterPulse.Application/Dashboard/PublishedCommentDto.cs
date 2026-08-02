namespace MasterPulse.Application.Dashboard;

public sealed record PublishedCommentDto(
    Guid SurveyResponseId,
    string Text,
    DateTime RespondedAt,
    string ProfessionalName,
    string PatientDisplayName,
    int NursingScore,
    int MedicalScore);
