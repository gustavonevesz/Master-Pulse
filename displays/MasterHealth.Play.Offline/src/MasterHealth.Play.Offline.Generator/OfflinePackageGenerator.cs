using System.Security.Cryptography;
using System.Text.Json;
using MasterPulse.Application.Dashboard;

namespace MasterHealth.Play.Offline.Generator;

public sealed class OfflinePackageGenerator : IDisposable
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    private readonly OfflinePackageOptions _options;
    private readonly FullHdSlideRenderer _renderer;

    public OfflinePackageGenerator(string logoPath, OfflinePackageOptions? options = null)
    {
        _options = options ?? new OfflinePackageOptions();
        _options.Validate();
        _renderer = new FullHdSlideRenderer(logoPath, _options);
    }

    public async Task<OfflinePackageManifest> GenerateAsync(
        DashboardSnapshot snapshot,
        string outputDirectory,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentException.ThrowIfNullOrWhiteSpace(outputDirectory);

        Directory.CreateDirectory(outputDirectory);
        var files = new List<OfflinePackageFile>();

        await RenderAsync("slide-01-overview.jpg", "overview", canvas =>
            _renderer.DrawOverview(canvas, snapshot));
        await RenderAsync("slide-02-trend.jpg", "trend", canvas =>
            _renderer.DrawTrend(canvas, snapshot));
        await RenderAsync("slide-03-comments.jpg", "comments", canvas =>
            _renderer.DrawComments(canvas, snapshot));

        var overviewPath = Path.Combine(outputDirectory, "slide-01-overview.jpg");
        var fallbackPath = Path.Combine(outputDirectory, "fallback.jpg");
        File.Copy(overviewPath, fallbackPath, overwrite: true);
        files.Add(await DescribeAsync(fallbackPath, "fallback", 0, cancellationToken));

        var manifest = new OfflinePackageManifest(
            "Master Health Play Offline",
            snapshot.LastUpdatedAt.ToString("yyyyMMddHHmmss"),
            snapshot.LastUpdatedAt,
            _options.Width,
            _options.Height,
            files);
        var manifestPath = Path.Combine(outputDirectory, "manifest.json");
        await File.WriteAllTextAsync(
            manifestPath,
            JsonSerializer.Serialize(manifest, JsonOptions),
            cancellationToken);

        return manifest;

        async Task RenderAsync(
            string fileName,
            string purpose,
            Action<SkiaSharp.SKCanvas> draw)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var path = Path.Combine(outputDirectory, fileName);
            _renderer.Render(path, draw);
            files.Add(await DescribeAsync(
                path,
                purpose,
                _options.SlideDurationSeconds,
                cancellationToken));
        }
    }

    private static async Task<OfflinePackageFile> DescribeAsync(
        string path,
        string purpose,
        int durationSeconds,
        CancellationToken cancellationToken)
    {
        await using var stream = File.OpenRead(path);
        var hash = await SHA256.HashDataAsync(stream, cancellationToken);
        return new OfflinePackageFile(
            Path.GetFileName(path),
            stream.Length,
            Convert.ToHexString(hash),
            durationSeconds,
            purpose);
    }

    public void Dispose() => _renderer.Dispose();
}
