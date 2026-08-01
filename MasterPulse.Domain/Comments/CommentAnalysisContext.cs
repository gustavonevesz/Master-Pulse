namespace MasterPulse.Domain.Comments;

public sealed record CommentAnalysisContext(
    int NursingScore,
    int MedicalScore,
    string? OriginalComment,
    string NormalizedComment,
    string? PatientName = null);
