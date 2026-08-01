namespace MasterPulse.Application.Surveys;

public sealed record RawSurveyResponse(
    int SourceRowNumber,
    DateTime RespondedAt,
    string NurseName,
    string ProfessionalName,
    string? PatientName,
    string? PatientCpf,
    int NursingScore,
    int MedicalScore,
    string? Comment);
