namespace MasterPulse.Domain.Comments;

public sealed record CommentRuleResult(
    bool IsMatch,
    CommentDecision? Decision = null,
    string? ReasonCode = null)
{
    public static CommentRuleResult Continue() => new(false);

    public static CommentRuleResult Block(CommentDecision decision, string reasonCode) =>
        new(true, decision, reasonCode);
}
