using MasterPulse.Application.Surveys;
using MasterPulse.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MasterPulse.Infrastructure.Persistence;

public sealed class EfSurveyResponseRepository(MasterPulseDbContext dbContext) : ISurveyResponseRepository
{
    public async Task<IReadOnlyCollection<SurveyResponse>> GetAllAsync(
        CancellationToken cancellationToken) =>
        await dbContext.SurveyResponses
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlySet<string>> GetExistingSourceHashesAsync(
        IReadOnlyCollection<string> sourceHashes,
        CancellationToken cancellationToken)
    {
        if (sourceHashes.Count == 0)
            return new HashSet<string>(StringComparer.Ordinal);

        var hashes = await dbContext.SurveyResponses
            .AsNoTracking()
            .Where(response => sourceHashes.Contains(response.SourceHash))
            .Select(response => response.SourceHash)
            .ToListAsync(cancellationToken);

        return hashes.ToHashSet(StringComparer.Ordinal);
    }

    public async Task AddRangeAsync(
        IReadOnlyCollection<SurveyResponse> responses,
        CancellationToken cancellationToken)
    {
        if (responses.Count == 0)
            return;

        await dbContext.SurveyResponses.AddRangeAsync(responses, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
