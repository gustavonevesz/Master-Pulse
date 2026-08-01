using MasterPulse.Domain.Comments;

namespace MasterPulse.Application.Comments.Rules;

public sealed class PositiveExpressionRule : ICommentRule
{
    private readonly string[] _expressions;

    public PositiveExpressionRule(CommentFilterOptions options, ICommentNormalizer normalizer) =>
        _expressions = options.PositiveExpressions.Select(normalizer.Normalize).Where(x => x.Length > 0).ToArray();

    public CommentRuleResult Evaluate(CommentAnalysisContext context) =>
        PhraseMatcher.ContainsAny(context.NormalizedComment, _expressions)
            ? CommentRuleResult.Continue()
            : CommentRuleResult.Block(CommentDecision.BlockedByMissingPositiveExpression, "positive_expression_not_found");
}
