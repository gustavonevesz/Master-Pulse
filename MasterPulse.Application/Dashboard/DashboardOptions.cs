namespace MasterPulse.Application.Dashboard;

public sealed record DashboardOptions
{
    public int MinimumPositiveScore { get; init; } = 8;
    public int TrendMonths { get; init; } = 6;
    public int LatestCommentsLimit { get; init; } = 10;

    internal void Validate()
    {
        if (MinimumPositiveScore is < 0 or > 10)
            throw new ArgumentOutOfRangeException(nameof(MinimumPositiveScore));

        if (TrendMonths is < 1 or > 24)
            throw new ArgumentOutOfRangeException(nameof(TrendMonths));

        if (LatestCommentsLimit is < 1 or > 50)
            throw new ArgumentOutOfRangeException(nameof(LatestCommentsLimit));
    }
}
