using MasterPulse.Domain.Comments;

namespace MasterPulse.Application.Comments.Rules;

public sealed class ScoreRule(CommentFilterOptions options) : ICommentRule
{
    public CommentRuleResult Evaluate(CommentAnalysisContext context) =>
        context.NursingScore < options.MinimumNursingScore || context.NursingScore > 10 ||
        context.MedicalScore < options.MinimumMedicalScore || context.MedicalScore > 10
            ? CommentRuleResult.Block(CommentDecision.BlockedByScore, "score_outside_publication_range")
            : CommentRuleResult.Continue();
}
