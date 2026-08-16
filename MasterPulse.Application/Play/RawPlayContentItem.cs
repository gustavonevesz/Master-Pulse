namespace MasterPulse.Application.Play;

public sealed record RawPlayContentItem
{
    public string Id { get; init; } = string.Empty;
    public string Type { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string? Eyebrow { get; init; }
    public string? Body { get; init; }
    public string? ImageUrl { get; init; }
    public string? VideoUrl { get; init; }
    public string? PosterUrl { get; init; }
    public string VideoLayout { get; init; } = nameof(PlayVideoLayout.Fullscreen);
    public string VideoPlaybackMode { get; init; } = nameof(PlayVideoPlaybackMode.Cover);
    public bool IsMuted { get; init; } = true;
    public bool Loop { get; init; }
    public string? PersonName { get; init; }
    public string? Specialty { get; init; }
    public string? ProfessionalName { get; init; }
    public string? PatientDisplayName { get; init; }
    public int? NursingScore { get; init; }
    public int? MedicalScore { get; init; }
    public IReadOnlyList<string> Steps { get; init; } = [];
    public string? CallToAction { get; init; }
    public bool IsActive { get; init; }
    public bool IsApprovedForPublicDisplay { get; init; }
    public int Sequence { get; init; }
    public int Priority { get; init; }
    public int DurationSeconds { get; init; } = 12;
    public DateTimeOffset? StartsAt { get; init; }
    public DateTimeOffset? EndsAt { get; init; }
}
