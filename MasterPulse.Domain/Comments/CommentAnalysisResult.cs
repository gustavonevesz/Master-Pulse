namespace MasterPulse.Domain.Comments;

public sealed record CommentAnalysisResult(
    CommentDecision Decision,
    string ReasonCode,
    string NormalizedComment);
