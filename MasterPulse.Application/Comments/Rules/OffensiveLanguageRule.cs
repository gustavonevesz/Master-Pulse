using MasterPulse.Domain.Comments;

namespace MasterPulse.Application.Comments.Rules;

public sealed class OffensiveLanguageRule : ICommentRule
{
    private readonly string[] _expressions;

    public OffensiveLanguageRule(CommentFilterOptions options, ICommentNormalizer normalizer) =>
        _expressions = options.OffensiveExpressions.Select(normalizer.Normalize).Where(x => x.Length > 0).ToArray();

    public CommentRuleResult Evaluate(CommentAnalysisContext context) =>
        PhraseMatcher.ContainsAny(context.NormalizedComment, _expressions)
            ? CommentRuleResult.Block(CommentDecision.BlockedByOffensiveLanguage, "offensive_language_detected")
            : CommentRuleResult.Continue();
}
