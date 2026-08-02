namespace MasterHealth.Play.Offline.Generator;

public sealed record OfflinePackageManifest(
    string Product,
    string Version,
    DateTimeOffset GeneratedAt,
    int Width,
    int Height,
    IReadOnlyList<OfflinePackageFile> Files);

public sealed record OfflinePackageFile(
    string FileName,
    long SizeBytes,
    string Sha256,
    int DurationSeconds,
    string Purpose);
