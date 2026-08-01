using System.Text.RegularExpressions;

namespace MasterPulse.Application.Comments.Rules;

internal static class PhraseMatcher
{
    public static bool ContainsAny(string text, IEnumerable<string> phrases) => phrases.Any(phrase =>
        Regex.IsMatch(text, $@"\b{Regex.Escape(phrase)}\b", RegexOptions.CultureInvariant,
            TimeSpan.FromMilliseconds(100)));
}
