using System.Text.RegularExpressions;
using MasterPulse.Domain.Comments;

namespace MasterPulse.Application.Comments.Rules;

public sealed partial class PersonalDataRule(ICommentNormalizer normalizer) : ICommentRule
{
    public CommentRuleResult Evaluate(CommentAnalysisContext context)
    {
        var original = context.OriginalComment ?? string.Empty;
        var containsPersonalData = CpfRegex().IsMatch(original) ||
                                   PhoneRegex().IsMatch(original) ||
                                   EmailRegex().IsMatch(original) ||
                                   AddressRegex().IsMatch(context.NormalizedComment) ||
                                   ContainsPatientName(context.NormalizedComment, context.PatientName);

        return containsPersonalData
            ? CommentRuleResult.Block(CommentDecision.BlockedByPersonalData, "personal_data_detected")
            : CommentRuleResult.Continue();
    }

    private bool ContainsPatientName(string comment, string? patientName)
    {
        var normalizedName = normalizer.Normalize(patientName);
        if (normalizedName.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length < 2)
            return false;

        return Regex.IsMatch(comment, $@"\b{Regex.Escape(normalizedName)}\b", RegexOptions.CultureInvariant,
            TimeSpan.FromMilliseconds(100));
    }

    [GeneratedRegex(@"(?<!\d)\d{3}[.\s-]?\d{3}[.\s-]?\d{3}[-.\s]?\d{2}(?!\d)", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 100)]
    private static partial Regex CpfRegex();

    [GeneratedRegex(@"(?<!\d)(?:\+?55\s*)?(?:\(?\d{2}\)?\s*)?9?\d{4}[-\s]?\d{4}(?!\d)", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 100)]
    private static partial Regex PhoneRegex();

    [GeneratedRegex(@"\b[A-Z0-9._%+-]+@[A-Z0-9.-]+\.[A-Z]{2,}\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 100)]
    private static partial Regex EmailRegex();

    [GeneratedRegex(@"\b(?:rua|avenida|av|travessa|alameda|rodovia)\s+[a-z]", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 100)]
    private static partial Regex AddressRegex();
}
