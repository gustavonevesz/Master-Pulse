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
