using MasterPulse.Domain.Comments;

namespace MasterPulse.Domain.Entities;

public sealed class SurveyResponse
{
    public Guid Id { get; set; }
    public string SourceHash { get; set; } = string.Empty;
    public DateTime RespondedAt { get; set; }
    public string NurseName { get; set; } = string.Empty;
    public string ProfessionalName { get; set; } = string.Empty;
    public string? PatientDisplayName { get; set; }
    public int NursingScore { get; set; }
    public int MedicalScore { get; set; }
    public string? OriginalComment { get; set; }
    public string? NormalizedComment { get; set; }
    public CommentDecision CommentDecision { get; set; }
    public string? DecisionReason { get; set; }
    public DateTime ImportedAt { get; set; }
}
