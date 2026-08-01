using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace MasterPulse.Application.Comments;

public sealed partial class PortugueseCommentNormalizer : ICommentNormalizer
{
    public string Normalize(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return string.Empty;

        var decomposed = text.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(decomposed.Length);

        foreach (var character in decomposed)
        {
            var category = CharUnicodeInfo.GetUnicodeCategory(character);
            if (category == UnicodeCategory.NonSpacingMark)
                continue;

            builder.Append(char.IsLetterOrDigit(character) ? character : ' ');
        }

        var withoutExcessiveLetters = RepeatedLettersRegex().Replace(builder.ToString(), "$1$1");
        return WhitespaceRegex().Replace(withoutExcessiveLetters, " ").Trim();
    }

    [GeneratedRegex(@"([a-z])\1{2,}", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 100)]
    private static partial Regex RepeatedLettersRegex();

    [GeneratedRegex(@"\s+", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 100)]
    private static partial Regex WhitespaceRegex();
}
