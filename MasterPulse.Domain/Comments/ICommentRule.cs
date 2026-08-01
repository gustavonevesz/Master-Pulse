namespace MasterPulse.Domain.Comments;

public interface ICommentRule
{
    CommentRuleResult Evaluate(CommentAnalysisContext context);
}
