namespace MasterPulse.Application.Dashboard;

public sealed record DashboardSnapshot(
    int TotalResponses,
    decimal AverageNursingScore,
    decimal AverageMedicalScore,
    decimal PositiveScorePercentage,
    int ResponsesThisMonth,
    IReadOnlyList<SatisfactionTrendPoint> SatisfactionTrend,
    IReadOnlyList<PublishedCommentDto> LatestComments,
    DateTimeOffset LastUpdatedAt);
