using MasterPulse.Application.Comments.Rules;
using MasterPulse.Domain.Comments;

namespace MasterPulse.Application.Comments;

public sealed class CommentClassifier
{
    private readonly ICommentNormalizer _normalizer;
    private readonly IReadOnlyCollection<ICommentRule> _rules;

    public CommentClassifier(CommentFilterOptions? options = null, ICommentNormalizer? normalizer = null)
    {
        options ??= new CommentFilterOptions();
        _normalizer = normalizer ?? new PortugueseCommentNormalizer();
        _rules =
        [
            new ScoreRule(options),
            new EmptyCommentRule(),
            new TextLengthRule(options),
            new PersonalDataRule(_normalizer),
            new OffensiveLanguageRule(options, _normalizer),
            new NegativeContentRule(options, _normalizer),
            new PositiveExpressionRule(options, _normalizer)
        ];
    }

    public CommentAnalysisResult Classify(int nursingScore, int medicalScore, string? comment, string? patientName = null)
    {
        var normalized = _normalizer.Normalize(comment);
        var context = new CommentAnalysisContext(nursingScore, medicalScore, comment, normalized, patientName);

        foreach (var rule in _rules)
        {
            var result = rule.Evaluate(context);
            if (result.IsMatch)
                return new CommentAnalysisResult(result.Decision!.Value, result.ReasonCode!, normalized);
        }

        return new CommentAnalysisResult(CommentDecision.Published, "all_publication_rules_passed", normalized);
    }
}
