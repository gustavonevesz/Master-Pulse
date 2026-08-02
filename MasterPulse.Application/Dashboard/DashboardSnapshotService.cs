using MasterPulse.Application.Surveys;

namespace MasterPulse.Application.Dashboard;

public sealed class DashboardSnapshotService(
    ISurveyResponseRepository repository,
    DashboardSnapshotCalculator calculator,
    TimeProvider? timeProvider = null)
{
    private readonly TimeProvider _timeProvider = timeProvider ?? TimeProvider.System;

    public async Task<DashboardSnapshot> GetAsync(CancellationToken cancellationToken)
    {
        var responses = await repository.GetAllAsync(cancellationToken);
        return calculator.Calculate(responses, _timeProvider.GetLocalNow());
    }
}
