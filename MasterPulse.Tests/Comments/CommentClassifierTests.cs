using MasterPulse.Application.Comments;
using MasterPulse.Domain.Comments;

namespace MasterPulse.Tests.Comments;

public sealed class CommentClassifierTests
{
    private readonly CommentClassifier _classifier = new();

    public static TheoryData<int, int, string, CommentDecision> RequiredScenarios => new()
    {
        { 10, 10, "Fui muito bem atendida. Equipe excelente e atenciosa.", CommentDecision.Published },
        { 9, 10, "Não tenho nada a reclamar. O atendimento foi ótimo.", CommentDecision.Published },
        { 8, 8, "Equipe muito cuidadosa e profissional.", CommentDecision.Published },
        { 7, 10, "Equipe excelente.", CommentDecision.BlockedByScore },
        { 10, 6, "Médico muito atencioso.", CommentDecision.BlockedByScore },
        { 10, 10, "O atendimento ficou a desejar.", CommentDecision.BlockedByNegativeContent },
        { 10, 10, "Não fui atendida bem.", CommentDecision.BlockedByNegativeContent },
        { 10, 10, "Precisa melhorar o atendimento de pós.", CommentDecision.BlockedByNegativeContent },
        { 10, 10, "O médico foi excelente, mas o pós-atendimento ficou a desejar.", CommentDecision.BlockedByMixedContent },
        { 10, 10, "A cirurgia ficou linda, porém faltaram esclarecimentos.", CommentDecision.BlockedByMixedContent },
        { 10, 10, "Fui atendida na terça-feira.", CommentDecision.BlockedByMissingPositiveExpression },
        { 10, 10, "Fui muito bem atendida. Meu CPF é 123.456.789-00.", CommentDecision.BlockedByPersonalData },
        { 10, 10, "Equipe excelente. Meu telefone é (11) 99999-9999.", CommentDecision.BlockedByPersonalData }
    };

    [Theory]
    [MemberData(nameof(RequiredScenarios))]
    public void Classify_ReturnsExpectedDecision(int nursing, int medical, string comment, CommentDecision expected)
    {
        var result = _classifier.Classify(nursing, medical, comment);

        Assert.Equal(expected, result.Decision);
    }

    [Fact]
    public void Classify_BlocksFlexibleNegativePattern()
    {
        var result = _classifier.Classify(10, 10, "Não fui, infelizmente, muito bem atendida.");

        Assert.Equal(CommentDecision.BlockedByNegativeContent, result.Decision);
    }

    [Fact]
    public void Classify_ComplaintExceptionDoesNotHideAnotherCriticism()
    {
        var result = _classifier.Classify(10, 10,
            "Não tenho nada a reclamar do médico, mas a recepção foi horrível e ele foi excelente.");

        Assert.Equal(CommentDecision.BlockedByMixedContent, result.Decision);
    }

    [Fact]
    public void Classify_BlocksPatientFullName()
    {
        var result = _classifier.Classify(10, 10,
            "Equipe excelente. Eu sou Maria da Silva.", "Maria da Silva");

        Assert.Equal(CommentDecision.BlockedByPersonalData, result.Decision);
    }

    [Fact]
    public void Classify_BlocksEmptyComment()
    {
        var result = _classifier.Classify(10, 10, "  ");

        Assert.Equal(CommentDecision.BlockedByEmptyComment, result.Decision);
    }

    [Fact]
    public void Classify_BlocksCommentOverMaximumLength()
    {
        var result = _classifier.Classify(10, 10, "excelente " + new string('a', 280));

        Assert.Equal(CommentDecision.BlockedByInvalidText, result.Decision);
    }
}
