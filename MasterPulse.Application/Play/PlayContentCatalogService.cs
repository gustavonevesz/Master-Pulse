namespace MasterPulse.Application.Play;

public sealed class PlayContentCatalogService(
    IEnumerable<IPlayContentSource> sources,
    TimeProvider? timeProvider = null)
{
    private readonly IReadOnlyList<IPlayContentSource> _sources = sources.ToArray();
    private readonly TimeProvider _timeProvider = timeProvider ?? TimeProvider.System;

    public async Task<PlayContentCatalog> GetAsync(CancellationToken cancellationToken)
    {
        var generatedAt = _timeProvider.GetUtcNow();
        var items = new List<PlayContentItem>();
        var issues = new List<PlayContentIssue>();
        var identifiers = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var source in _sources)
        {
            var rawItems = await source.GetContentAsync(cancellationToken);
            foreach (var raw in rawItems)
            {
                cancellationToken.ThrowIfCancellationRequested();

                if (!raw.IsActive || !raw.IsApprovedForPublicDisplay ||
                    raw.StartsAt > generatedAt || raw.EndsAt < generatedAt)
                    continue;

                var id = Clean(raw.Id);
                if (id is null)
                {
                    issues.Add(new PlayContentIssue(null, "missing_id"));
                    continue;
                }

                if (identifiers.Contains(id))
                {
                    issues.Add(new PlayContentIssue(id, "duplicate_id"));
                    continue;
                }

                if (!Enum.TryParse<PlayContentType>(Clean(raw.Type), true, out var type))
                {
                    issues.Add(new PlayContentIssue(id, "unknown_content_type"));
                    continue;
                }

                var title = Clean(raw.Title);
                if (title is null && type != PlayContentType.LifestyleVideo)
                {
                    issues.Add(new PlayContentIssue(id, "missing_title"));
                    continue;
                }

                if (raw.DurationSeconds is < 8 or > 60)
                {
                    issues.Add(new PlayContentIssue(id, "duration_outside_range"));
                    continue;
                }

                var imageUrl = Clean(raw.ImageUrl);
                if (imageUrl is not null && !IsSafeMediaUrl(imageUrl))
                {
                    issues.Add(new PlayContentIssue(id, "unsafe_image_url"));
                    continue;
                }

                var body = Clean(raw.Body);
                var personName = Clean(raw.PersonName);
                var professionalName = Clean(raw.ProfessionalName);
                var steps = raw.Steps.Select(Clean).Where(step => step is not null).Cast<string>().ToArray();
                var video = BuildVideoSettings(raw, id, type, issues);
                if (type == PlayContentType.LifestyleVideo && video is null)
                    continue;

                if (!HasRequiredContent(type, body, personName, professionalName, steps))
                {
                    issues.Add(new PlayContentIssue(id, "missing_required_content"));
                    continue;
                }

                identifiers.Add(id);
                items.Add(new PlayContentItem(
                    id,
                    type,
                    title,
                    Clean(raw.Eyebrow),
                    body,
                    imageUrl,
                    personName,
                    Clean(raw.Specialty),
                    professionalName,
                    Clean(raw.PatientDisplayName),
                    ValidScore(raw.NursingScore),
                    ValidScore(raw.MedicalScore),
                    steps,
                    Clean(raw.CallToAction),
                    raw.Sequence,
                    raw.Priority,
                    raw.DurationSeconds,
                    video));
            }
        }

        return new PlayContentCatalog(
            items.OrderBy(item => item.Sequence).ThenByDescending(item => item.Priority).ToArray(),
            issues,
            generatedAt);
    }

    private static bool HasRequiredContent(
        PlayContentType type,
        string? body,
        string? personName,
        string? professionalName,
        IReadOnlyCollection<string> steps) => type switch
        {
            PlayContentType.Doctor => personName is not null,
            PlayContentType.Testimonial => body is not null && professionalName is not null,
            PlayContentType.Journey => steps.Count > 0,
            _ => true
        };

    private static int? ValidScore(int? score) => score is >= 0 and <= 10 ? score : null;

    private static string? Clean(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        return string.Join(' ', value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
    }

    private static PlayVideoSettings? BuildVideoSettings(
        RawPlayContentItem raw,
        string id,
        PlayContentType type,
        ICollection<PlayContentIssue> issues)
    {
        if (type != PlayContentType.LifestyleVideo)
            return null;

        var sourceUrl = Clean(raw.VideoUrl);
        if (sourceUrl is null)
        {
            issues.Add(new PlayContentIssue(id, "missing_video_url"));
            return null;
        }

        if (!IsSafeMediaUrl(sourceUrl))
        {
            issues.Add(new PlayContentIssue(id, "unsafe_video_url"));
            return null;
        }

        var posterUrl = Clean(raw.PosterUrl);
        if (posterUrl is not null && !IsSafeMediaUrl(posterUrl))
        {
            issues.Add(new PlayContentIssue(id, "unsafe_poster_url"));
            return null;
        }

        if (!Enum.TryParse<PlayVideoLayout>(Clean(raw.VideoLayout), true, out var layout))
        {
            issues.Add(new PlayContentIssue(id, "unknown_video_layout"));
            return null;
        }

        if (!Enum.TryParse<PlayVideoPlaybackMode>(Clean(raw.VideoPlaybackMode), true, out var playbackMode))
        {
            issues.Add(new PlayContentIssue(id, "unknown_video_playback_mode"));
            return null;
        }

        if (!raw.IsMuted)
        {
            issues.Add(new PlayContentIssue(id, "video_audio_not_supported"));
            return null;
        }

        return new PlayVideoSettings(sourceUrl, posterUrl, layout, playbackMode, raw.IsMuted, raw.Loop);
    }

    private static bool IsSafeMediaUrl(string value)
    {
        if (value.Contains("..", StringComparison.Ordinal) ||
            value.Contains('\\') ||
            value.StartsWith("//", StringComparison.Ordinal) ||
            value.IndexOfAny(['"', '\'', '(', ')']) >= 0)
            return false;

        if (Uri.TryCreate(value, UriKind.Absolute, out var absolute))
            return absolute.Scheme == Uri.UriSchemeHttps;

        return value.StartsWith('/') || Uri.TryCreate(value, UriKind.Relative, out _);
    }
}
