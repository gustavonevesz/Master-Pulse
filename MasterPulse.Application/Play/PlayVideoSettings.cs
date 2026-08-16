namespace MasterPulse.Application.Play;

public enum PlayVideoLayout
{
    Fullscreen,
    Editorial,
    Visual
}

public enum PlayVideoPlaybackMode
{
    Cover,
    Contain
}

public sealed record PlayVideoSettings(
    string SourceUrl,
    string? PosterUrl,
    PlayVideoLayout Layout,
    PlayVideoPlaybackMode PlaybackMode,
    bool IsMuted,
    bool Loop);
