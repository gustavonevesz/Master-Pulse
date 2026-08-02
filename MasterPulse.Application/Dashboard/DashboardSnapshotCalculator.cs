using MasterPulse.Domain.Comments;
using MasterPulse.Domain.Entities;

namespace MasterPulse.Application.Dashboard;

public sealed class DashboardSnapshotCalculator
{
    private readonly DashboardOptions _options;

    public DashboardSnapshotCalculator(DashboardOptions? options = null)
    {
        _options = options ?? new DashboardOptions();
        _options.Validate();
    }

    public DashboardSnapshot Calculate(
        IReadOnlyCollection<SurveyResponse> responses,
        DateTimeOffset generatedAt)
    {
        ArgumentNullException.ThrowIfNull(responses);

        var responseList = responses.ToArray();
        var currentMonth = new DateTime(generatedAt.Year, generatedAt.Month, 1);

        return new DashboardSnapshot(
            responseList.Length,
            Average(responseList, response => response.NursingScore),
            Average(responseList, response => response.MedicalScore),
            Percentage(responseList.Count(IsPositive), responseList.Length),
            responseList.Count(response => IsInMonth(response.RespondedAt, currentMonth)),
            BuildTrend(responseList, currentMonth),
            BuildLatestComments(responseList),
            generatedAt);
    }

    private IReadOnlyList<SatisfactionTrendPoint> BuildTrend(
        IReadOnlyCollection<SurveyResponse> responses,
        DateTime currentMonth)
    {
        var firstMonth = currentMonth.AddMonths(-(_options.TrendMonths - 1));
        var points = new List<SatisfactionTrendPoint>(_options.TrendMonths);

        for (var index = 0; index < _options.TrendMonths; index++)
        {
            var month = firstMonth.AddMonths(index);
            var monthResponses = responses
                .Where(response => IsInMonth(response.RespondedAt, month))
                .ToArray();

            points.Add(new SatisfactionTrendPoint(
                DateOnly.FromDateTime(month),
                monthResponses.Length,
                monthResponses.Length == 0
                    ? null
                    : Average(monthResponses, response =>
                        (response.NursingScore + response.MedicalScore) / 2m),
                monthResponses.Length == 0
                    ? null
                    : Percentage(monthResponses.Count(IsPositive), monthResponses.Length)));
        }

        return points;
    }

    private IReadOnlyList<PublishedCommentDto> BuildLatestComments(
        IEnumerable<SurveyResponse> responses) =>
        responses
            .Where(response =>
                response.CommentDecision == CommentDecision.Published &&
                !string.IsNullOrWhiteSpace(response.OriginalComment))
            .OrderByDescending(response => response.RespondedAt)
            .ThenByDescending(response => response.Id)
            .Take(_options.LatestCommentsLimit)
            .Select(response => new PublishedCommentDto(
                response.Id,
                response.OriginalComment!,
                response.RespondedAt,
                response.ProfessionalName,
                response.PatientDisplayName ?? "Paciente Master Health",
                response.NursingScore,
                response.MedicalScore))
            .ToArray();

    private bool IsPositive(SurveyResponse response) =>
        response.NursingScore is >= 0 and <= 10 &&
        response.MedicalScore is >= 0 and <= 10 &&
        response.NursingScore >= _options.MinimumPositiveScore &&
        response.MedicalScore >= _options.MinimumPositiveScore;

    private static bool IsInMonth(DateTime value, DateTime month) =>
        value.Year == month.Year && value.Month == month.Month;

    private static decimal Average<T>(
        IReadOnlyCollection<T> values,
        Func<T, decimal> selector) =>
        values.Count == 0
            ? 0m
            : Round(values.Average(selector));

    private static decimal Percentage(int matching, int total) =>
        total == 0 ? 0m : Round(matching * 100m / total);

    private static decimal Round(decimal value) =>
        decimal.Round(value, 2, MidpointRounding.AwayFromZero);
}
