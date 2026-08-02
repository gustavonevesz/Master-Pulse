using MasterPulse.Domain.Entities;

namespace MasterPulse.Application.Surveys;

public interface ISurveyResponseRepository
{
    Task<IReadOnlyCollection<SurveyResponse>> GetAllAsync(
        CancellationToken cancellationToken);

    Task<IReadOnlySet<string>> GetExistingSourceHashesAsync(
        IReadOnlyCollection<string> sourceHashes,
        CancellationToken cancellationToken);

    Task AddRangeAsync(
        IReadOnlyCollection<SurveyResponse> responses,
        CancellationToken cancellationToken);
}
