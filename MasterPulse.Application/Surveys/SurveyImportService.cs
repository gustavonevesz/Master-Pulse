using MasterPulse.Application.Comments;
using MasterPulse.Domain.Comments;
using MasterPulse.Domain.Entities;

namespace MasterPulse.Application.Surveys;

public sealed class SurveyImportService(
    ISurveyResponseSource source,
    ISurveyResponseRepository repository,
    CommentClassifier classifier,
    TimeProvider? timeProvider = null)
{
    private readonly TimeProvider _timeProvider = timeProvider ?? TimeProvider.System;

    public async Task<SurveyImportResult> ImportAsync(CancellationToken cancellationToken)
    {
        var rawResponses = await source.GetResponsesAsync(cancellationToken);
        var candidates = rawResponses
            .Select(response => new ImportCandidate(response, SurveyResponseSourceHash.Create(response)))
            .ToArray();
        var distinctHashes = candidates.Select(candidate => candidate.SourceHash).Distinct().ToArray();
        var existingHashes = await repository.GetExistingSourceHashesAsync(distinctHashes, cancellationToken);
        var seenHashes = new HashSet<string>(existingHashes, StringComparer.Ordinal);
        var imported = new List<SurveyResponse>();
        var decisions = new Dictionary<string, int>(StringComparer.Ordinal);
        var duplicates = 0;

        foreach (var candidate in candidates)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (!seenHashes.Add(candidate.SourceHash))
            {
                duplicates++;
                continue;
            }

            var analysis = classifier.Classify(
                candidate.Response.NursingScore,
                candidate.Response.MedicalScore,
                candidate.Response.Comment,
                candidate.Response.PatientName);
            var mayPersistComment = analysis.Decision == CommentDecision.Published;

            imported.Add(new SurveyResponse
            {
                Id = Guid.NewGuid(),
                SourceHash = candidate.SourceHash,
                RespondedAt = candidate.Response.RespondedAt,
                NurseName = candidate.Response.NurseName,
                ProfessionalName = candidate.Response.ProfessionalName,
                PatientDisplayName = mayPersistComment ? CleanDisplayName(candidate.Response.PatientName) : null,
                NursingScore = candidate.Response.NursingScore,
                MedicalScore = candidate.Response.MedicalScore,
                OriginalComment = mayPersistComment ? CleanDisplayText(candidate.Response.Comment) : null,
                NormalizedComment = mayPersistComment ? analysis.NormalizedComment : null,
                CommentDecision = analysis.Decision,
                DecisionReason = analysis.ReasonCode,
                ImportedAt = _timeProvider.GetLocalNow().DateTime
            });

            var decision = analysis.Decision.ToString();
            decisions[decision] = decisions.GetValueOrDefault(decision) + 1;
        }

        if (imported.Count > 0)
            await repository.AddRangeAsync(imported, cancellationToken);

        return new SurveyImportResult(rawResponses.Count, imported.Count, duplicates, decisions);
    }

    private static string? CleanDisplayName(string? name)
    {
        var cleaned = CleanDisplayText(name);
        return cleaned is { Length: > 200 } ? cleaned[..200].TrimEnd() : cleaned;
    }

    private static string? CleanDisplayText(string? comment)
    {
        if (string.IsNullOrWhiteSpace(comment))
            return null;

        return string.Join(' ', comment.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
    }

    private sealed record ImportCandidate(RawSurveyResponse Response, string SourceHash);
}
