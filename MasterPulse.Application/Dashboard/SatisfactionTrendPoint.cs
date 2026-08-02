namespace MasterPulse.Application.Dashboard;

public sealed record SatisfactionTrendPoint(
    DateOnly Month,
    int ResponseCount,
    decimal? AverageScore,
    decimal? PositiveScorePercentage);
