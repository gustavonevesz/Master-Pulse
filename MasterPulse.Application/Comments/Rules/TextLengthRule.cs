using MasterPulse.Domain.Comments;

namespace MasterPulse.Application.Comments.Rules;

public sealed class TextLengthRule(CommentFilterOptions options) : ICommentRule
{
    public CommentRuleResult Evaluate(CommentAnalysisContext context) =>
        (context.OriginalComment?.Trim().Length ?? 0) < options.MinimumCommentLength ||
        (context.OriginalComment?.Trim().Length ?? 0) > options.MaximumCommentLength
            ? CommentRuleResult.Block(CommentDecision.BlockedByInvalidText, "comment_length_outside_range")
            : CommentRuleResult.Continue();
}
