using System.Text.RegularExpressions;
using MasterPulse.Domain.Comments;

namespace MasterPulse.Application.Comments.Rules;

public sealed class NegativeContentRule : ICommentRule
{
    private static readonly Regex[] FlexiblePatterns =
    [
        Create(@"\bnao\s+fui.{0,40}\bbem\s+atendid[oa]s?\b"),
        Create(@"\bfalt(?:a|ou|aram).{0,40}\b(atencao|cuidados?|explicacoes?|esclarecimentos?|orientacoes?|suporte)\b"),
        Create(@"\bnao.{0,30}\b(gostei|recomendo|voltaria|resolveu|explicou|esclareceu)\b"),
        Create(@"\b(mal|pessimamente).{0,20}\batendid[oa]s?\b"),
        Create(@"\b(precisa|poderia|deveria|tem que).{0,20}\bmelhorar\b"),
        Create(@"\b(falta|faltou|faltaram|sem).{0,20}\b(atencao|cuidados?|suporte|orientacoes?|explicacoes?|esclarecimentos?)\b")
    ];

    private readonly string[] _negativeExpressions;
    private readonly string[] _positiveExpressions;

    public NegativeContentRule(CommentFilterOptions options, ICommentNormalizer normalizer)
    {
        _negativeExpressions = options.NegativeExpressions.Select(normalizer.Normalize).Where(x => x.Length > 0).ToArray();
        _positiveExpressions = options.PositiveExpressions.Select(normalizer.Normalize).Where(x => x.Length > 0).ToArray();
    }

    public CommentRuleResult Evaluate(CommentAnalysisContext context)
    {
        var textWithoutExceptions = RemoveComplaintExceptions(context.NormalizedComment);
        var matchingPatterns = FlexiblePatterns.Where(pattern => pattern.IsMatch(textWithoutExceptions)).ToArray();
        var matchingExpressions = _negativeExpressions
            .Where(expression => PhraseMatcher.ContainsAny(textWithoutExceptions, [expression]))
            .ToArray();
        var negative = matchingExpressions.Length > 0 || matchingPatterns.Length > 0;
        if (!negative)
            return CommentRuleResult.Continue();

        var textOutsideCriticism = matchingPatterns.Aggregate(textWithoutExceptions,
            (current, pattern) => pattern.Replace(current, " "));
        textOutsideCriticism = matchingExpressions.Aggregate(textOutsideCriticism,
            (current, expression) => Regex.Replace(current, $@"\b{Regex.Escape(expression)}\b", " ",
                RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(100)));
        var positive = PhraseMatcher.ContainsAny(textOutsideCriticism, _positiveExpressions);
        return CommentRuleResult.Block(
            positive ? CommentDecision.BlockedByMixedContent : CommentDecision.BlockedByNegativeContent,
            positive ? "positive_and_negative_content" : "negative_content_detected");
    }

    private static string RemoveComplaintExceptions(string text) =>
        ExceptionRegex.Replace(text, " ");

    private static readonly Regex ExceptionRegex = Create(
        @"\b(?:nao tenho nada a reclamar|nada a reclamar|sem nenhuma reclamacao|nao tenho reclamacoes)\b");

    private static Regex Create(string pattern) =>
        new(pattern, RegexOptions.CultureInvariant | RegexOptions.Compiled, TimeSpan.FromMilliseconds(100));
}
