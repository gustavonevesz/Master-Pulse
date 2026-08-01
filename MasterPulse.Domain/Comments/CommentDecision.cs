namespace MasterPulse.Domain.Comments;

public enum CommentDecision
{
    Published,
    BlockedByScore,
    BlockedByEmptyComment,
    BlockedByNegativeContent,
    BlockedByMixedContent,
    BlockedByMissingPositiveExpression,
    BlockedByPersonalData,
    BlockedByOffensiveLanguage,
    BlockedByInvalidText
}
