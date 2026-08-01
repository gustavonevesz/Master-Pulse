using MasterPulse.Domain.Comments;

namespace MasterPulse.Application.Comments.Rules;

public sealed class EmptyCommentRule : ICommentRule
{
    public CommentRuleResult Evaluate(CommentAnalysisContext context) =>
        string.IsNullOrWhiteSpace(context.NormalizedComment)
            ? CommentRuleResult.Block(CommentDecision.BlockedByEmptyComment, "empty_comment")
            : CommentRuleResult.Continue();
}
