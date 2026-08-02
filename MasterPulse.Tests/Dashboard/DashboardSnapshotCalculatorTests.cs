using MasterPulse.Application.Dashboard;
using MasterPulse.Domain.Comments;
using MasterPulse.Domain.Entities;

namespace MasterPulse.Tests.Dashboard;

public sealed class DashboardSnapshotCalculatorTests
{
    private static readonly DateTimeOffset GeneratedAt =
        new(2026, 8, 15, 12, 30, 0, TimeSpan.FromHours(-3));

    [Fact]
    public void Calculate_UsesEveryValidResponseAndBuildsExpectedIndicators()
    {
        var calculator = new DashboardSnapshotCalculator(new DashboardOptions
        {
            TrendMonths = 3,
            LatestCommentsLimit = 5
        });
        var responses = new[]
        {
            CreateResponse(new DateTime(2026, 6, 10), 6, 8, CommentDecision.BlockedByScore),
            CreateResponse(new DateTime(2026, 7, 10), 10, 10, CommentDecision.Published, "Atendimento excelente."),
            CreateResponse(new DateTime(2026, 8, 5), 8, 9, CommentDecision.Published, "Equipe muito atenciosa."),
            CreateResponse(new DateTime(2026, 8, 6), 7, 10, CommentDecision.BlockedByScore)
        };

        var snapshot = calculator.Calculate(responses, GeneratedAt);

        Assert.Equal(4, snapshot.TotalResponses);
        Assert.Equal(7.75m, snapshot.AverageNursingScore);
        Assert.Equal(9.25m, snapshot.AverageMedicalScore);
        Assert.Equal(50m, snapshot.PositiveScorePercentage);
        Assert.Equal(2, snapshot.ResponsesThisMonth);
        Assert.Equal(GeneratedAt, snapshot.LastUpdatedAt);

        Assert.Collection(
            snapshot.SatisfactionTrend,
            june => AssertTrend(june, new DateOnly(2026, 6, 1), 1, 7m, 0m),
            july => AssertTrend(july, new DateOnly(2026, 7, 1), 1, 10m, 100m),
            august => AssertTrend(august, new DateOnly(2026, 8, 1), 2, 8.5m, 50m));
    }

    [Fact]
    public void Calculate_ReturnsOnlyPublishedCommentsInNewestFirstOrder()
    {
        var calculator = new DashboardSnapshotCalculator(new DashboardOptions
        {
            TrendMonths = 1,
            LatestCommentsLimit = 2
        });
        var responses = new[]
        {
            CreateResponse(new DateTime(2026, 8, 1), 10, 10, CommentDecision.Published, "Primeiro elogio."),
            CreateResponse(new DateTime(2026, 8, 2), 10, 10, CommentDecision.BlockedByNegativeContent),
            CreateResponse(new DateTime(2026, 8, 3), 10, 10, CommentDecision.Published, "Segundo elogio."),
            CreateResponse(new DateTime(2026, 8, 4), 10, 10, CommentDecision.Published, "Terceiro elogio.")
        };

        var snapshot = calculator.Calculate(responses, GeneratedAt);

        Assert.Collection(
            snapshot.LatestComments,
            comment =>
            {
                Assert.Equal("Terceiro elogio.", comment.Text);
                Assert.Equal("Profissional Exemplo", comment.ProfessionalName);
                Assert.Equal("Paciente Exemplo", comment.PatientDisplayName);
                Assert.Equal(10, comment.NursingScore);
                Assert.Equal(10, comment.MedicalScore);
            },
            comment => Assert.Equal("Segundo elogio.", comment.Text));
    }

    [Fact]
    public void Calculate_WithNoResponses_ReturnsZerosAndEmptyMonths()
    {
        var calculator = new DashboardSnapshotCalculator(new DashboardOptions
        {
            TrendMonths = 2
        });

        var snapshot = calculator.Calculate([], GeneratedAt);

        Assert.Equal(0, snapshot.TotalResponses);
        Assert.Equal(0m, snapshot.AverageNursingScore);
        Assert.Equal(0m, snapshot.AverageMedicalScore);
        Assert.Equal(0m, snapshot.PositiveScorePercentage);
        Assert.Equal(0, snapshot.ResponsesThisMonth);
        Assert.Empty(snapshot.LatestComments);
        Assert.All(snapshot.SatisfactionTrend, point =>
        {
            Assert.Equal(0, point.ResponseCount);
            Assert.Null(point.AverageScore);
            Assert.Null(point.PositiveScorePercentage);
        });
    }

    [Theory]
    [InlineData(-1, 6, 10)]
    [InlineData(11, 6, 10)]
    [InlineData(8, 0, 10)]
    [InlineData(8, 25, 10)]
    [InlineData(8, 6, 0)]
    [InlineData(8, 6, 51)]
    public void Constructor_RejectsUnsafeOptions(
        int minimumScore,
        int trendMonths,
        int latestCommentsLimit)
    {
        var options = new DashboardOptions
        {
            MinimumPositiveScore = minimumScore,
            TrendMonths = trendMonths,
            LatestCommentsLimit = latestCommentsLimit
        };

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new DashboardSnapshotCalculator(options));
    }

    private static SurveyResponse CreateResponse(
        DateTime respondedAt,
        int nursingScore,
        int medicalScore,
        CommentDecision decision,
        string? comment = null) =>
        new()
        {
            Id = Guid.NewGuid(),
            SourceHash = Guid.NewGuid().ToString("N").PadRight(64, '0'),
            RespondedAt = respondedAt,
            NurseName = "Enfermeira Exemplo",
            ProfessionalName = "Profissional Exemplo",
            PatientDisplayName = "Paciente Exemplo",
            NursingScore = nursingScore,
            MedicalScore = medicalScore,
            OriginalComment = decision == CommentDecision.Published ? comment : null,
            NormalizedComment = decision == CommentDecision.Published ? comment?.ToLowerInvariant() : null,
            CommentDecision = decision,
            DecisionReason = "test",
            ImportedAt = respondedAt
        };

    private static void AssertTrend(
        SatisfactionTrendPoint actual,
        DateOnly month,
        int count,
        decimal average,
        decimal percentage)
    {
        Assert.Equal(month, actual.Month);
        Assert.Equal(count, actual.ResponseCount);
        Assert.Equal(average, actual.AverageScore);
        Assert.Equal(percentage, actual.PositiveScorePercentage);
    }
}
