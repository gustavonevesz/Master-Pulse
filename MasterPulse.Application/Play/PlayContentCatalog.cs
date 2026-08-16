namespace MasterPulse.Application.Play;

public sealed record PlayContentCatalog(
    IReadOnlyList<PlayContentItem> Items,
    IReadOnlyList<PlayContentIssue> Issues,
    DateTimeOffset GeneratedAt);

public sealed record PlayContentIssue(string? ItemId, string ReasonCode);
