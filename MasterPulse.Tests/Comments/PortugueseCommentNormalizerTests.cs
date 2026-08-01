using MasterPulse.Application.Comments;

namespace MasterPulse.Tests.Comments;

public sealed class PortugueseCommentNormalizerTests
{
    private readonly PortugueseCommentNormalizer _normalizer = new();

    [Theory]
    [InlineData("Não fui atendida BEM!!!", "nao fui atendida bem")]
    [InlineData("  HORRÍVEL\r\n atendimento  ", "horrivel atendimento")]
    [InlineData("Equipe EXCELENTEEEEE!!!", "equipe excelentee")]
    public void Normalize_ProducesDeterministicSearchText(string input, string expected)
    {
        Assert.Equal(expected, _normalizer.Normalize(input));
    }
}
