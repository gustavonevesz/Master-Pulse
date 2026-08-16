using MasterPulse.Application.Play;

namespace MasterPulse.Tests.Play;

public sealed class PlayContentCatalogServiceTests
{
    private static readonly DateTimeOffset Now = new(2026, 8, 16, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task GetAsync_PublishesOnlyApprovedActiveAndScheduledContent()
    {
        var source = new StubSource([
            Create("visible", "Dream", sequence: 2),
            Create("priority", "Procedure", sequence: 1, priority: 5),
            Create("inactive", "Dream") with { IsActive = false },
            Create("not-approved", "Dream") with { IsApprovedForPublicDisplay = false },
            Create("future", "Dream") with { StartsAt = Now.AddHours(1) },
            Create("expired", "Dream") with { EndsAt = Now.AddMinutes(-1) }
        ]);
        var service = new PlayContentCatalogService([source], new FixedTimeProvider(Now));

        var catalog = await service.GetAsync(CancellationToken.None);

        Assert.Collection(
            catalog.Items,
            item => Assert.Equal("priority", item.Id),
            item => Assert.Equal("visible", item.Id));
        Assert.Empty(catalog.Issues);
    }

    [Fact]
    public async Task GetAsync_NormalizesTextAndRejectsInvalidOrUnsafeItems()
    {
        var source = new StubSource([
            Create(" doctor ", " doctor ") with
            {
                Title = "  Dra.   Ana  ",
                PersonName = "  Dra.   Ana  ",
                Specialty = " Cirurgia   Plástica "
            },
            Create("duplicate", "Dream"),
            Create("DUPLICATE", "Dream"),
            Create("unknown", "Advertisement"),
            Create("unsafe-image", "Procedure") with { ImageUrl = "javascript:alert(1)" },
            Create("empty-journey", "Journey")
        ]);
        var service = new PlayContentCatalogService([source], new FixedTimeProvider(Now));

        var catalog = await service.GetAsync(CancellationToken.None);

        var doctor = Assert.Single(catalog.Items, item => item.Type == PlayContentType.Doctor);
        Assert.Equal("doctor", doctor.Id);
        Assert.Equal("Dra. Ana", doctor.Title);
        Assert.Equal("Cirurgia Plástica", doctor.Specialty);
        Assert.Contains(catalog.Issues, issue => issue.ReasonCode == "duplicate_id");
        Assert.Contains(catalog.Issues, issue => issue.ReasonCode == "unknown_content_type");
        Assert.Contains(catalog.Issues, issue => issue.ReasonCode == "unsafe_image_url");
        Assert.Contains(catalog.Issues, issue => issue.ReasonCode == "missing_required_content");
    }

    [Fact]
    public async Task GetAsync_AcceptsMutedLifestyleVideoWithoutTitle()
    {
        var source = new StubSource([
            Create("lifestyle", "LifestyleVideo") with
            {
                Title = " ",
                Body = "  Seu corpo.   Sua história.  Sua escolha. ",
                VideoUrl = "/media/demo/lifestyle-light.webm",
                PosterUrl = "/media/demo/lifestyle-light.jpg",
                VideoLayout = "Visual",
                VideoPlaybackMode = "Contain",
                IsMuted = true,
                Loop = true
            }
        ]);
        var service = new PlayContentCatalogService([source], new FixedTimeProvider(Now));

        var catalog = await service.GetAsync(CancellationToken.None);

        var item = Assert.Single(catalog.Items);
        Assert.Equal(PlayContentType.LifestyleVideo, item.Type);
        Assert.Null(item.Title);
        Assert.Equal("Seu corpo. Sua história. Sua escolha.", item.Body);
        Assert.NotNull(item.Video);
        Assert.Equal(PlayVideoLayout.Visual, item.Video.Layout);
        Assert.Equal(PlayVideoPlaybackMode.Contain, item.Video.PlaybackMode);
        Assert.True(item.Video.IsMuted);
        Assert.True(item.Video.Loop);
        Assert.Empty(catalog.Issues);
    }

    [Fact]
    public async Task GetAsync_RejectsLifestyleVideoWithoutSafeMutedSource()
    {
        var source = new StubSource([
            Create("missing", "LifestyleVideo"),
            Create("unsafe", "LifestyleVideo") with { VideoUrl = "http://example.test/video.mp4" },
            Create("audio", "LifestyleVideo") with
            {
                VideoUrl = "/media/demo/video.webm",
                IsMuted = false
            }
        ]);
        var service = new PlayContentCatalogService([source], new FixedTimeProvider(Now));

        var catalog = await service.GetAsync(CancellationToken.None);

        Assert.Empty(catalog.Items);
        Assert.Contains(catalog.Issues, issue => issue.ItemId == "missing" && issue.ReasonCode == "missing_video_url");
        Assert.Contains(catalog.Issues, issue => issue.ItemId == "unsafe" && issue.ReasonCode == "unsafe_video_url");
        Assert.Contains(catalog.Issues, issue => issue.ItemId == "audio" && issue.ReasonCode == "video_audio_not_supported");
    }

    private static RawPlayContentItem Create(
        string id,
        string type,
        int sequence = 0,
        int priority = 0) => new()
        {
            Id = id,
            Type = type,
            Title = "Conteúdo de teste",
            Body = type.Equals("Testimonial", StringComparison.OrdinalIgnoreCase) ? "Atendimento excelente." : null,
            ProfessionalName = type.Equals("Testimonial", StringComparison.OrdinalIgnoreCase) ? "Profissional Exemplo" : null,
            IsActive = true,
            IsApprovedForPublicDisplay = true,
            Sequence = sequence,
            Priority = priority,
            DurationSeconds = 12
        };

    private sealed class StubSource(IReadOnlyCollection<RawPlayContentItem> items) : IPlayContentSource
    {
        public Task<IReadOnlyCollection<RawPlayContentItem>> GetContentAsync(CancellationToken cancellationToken) =>
            Task.FromResult(items);
    }

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
