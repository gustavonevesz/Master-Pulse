namespace MasterPulse.Application.Play;

public sealed record PlayContentItem(
    string Id,
    PlayContentType Type,
    string? Title,
    string? Eyebrow,
    string? Body,
    string? ImageUrl,
    string? PersonName,
    string? Specialty,
    string? ProfessionalName,
    string? PatientDisplayName,
    int? NursingScore,
    int? MedicalScore,
    IReadOnlyList<string> Steps,
    string? CallToAction,
    int Sequence,
    int Priority,
    int DurationSeconds,
    PlayVideoSettings? Video);
