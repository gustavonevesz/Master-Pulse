using System.Security.Cryptography;
using System.Text.Json;
using MasterHealth.Play.Offline.Generator;
using MasterPulse.Application.Dashboard;
using SkiaSharp;

namespace MasterHealth.Play.Offline.Generator.Tests;

public sealed class OfflinePackageGeneratorTests
{
    [Fact]
    public async Task GenerateAsync_CreatesFullHdPackageWithVerifiedManifest()
    {
        var output = CreateTemporaryDirectory();
        try
        {
            await File.WriteAllTextAsync(Path.Combine(output, "slide-02-trend.jpg"), "legacy");
            using var generator = new OfflinePackageGenerator(LogoPath());

            var manifest = await generator.GenerateAsync(CreateSnapshot(), output);

            Assert.Equal("Master Health Play Offline", manifest.Product);
            Assert.Equal("20260801165000", manifest.Version);
            Assert.Equal(1920, manifest.Width);
            Assert.Equal(1080, manifest.Height);
            Assert.Equal(4, manifest.Files.Count);
            Assert.Equal(2, manifest.Files.Count(file => file.Purpose == "comments"));
            Assert.True(File.Exists(Path.Combine(output, "manifest.json")));

            foreach (var file in manifest.Files)
            {
                var path = Path.Combine(output, file.FileName);
                Assert.True(File.Exists(path));
                Assert.True(file.SizeBytes > 0);
                Assert.Equal(await Sha256Async(path), file.Sha256);

                using var bitmap = SKBitmap.Decode(path);
                Assert.NotNull(bitmap);
                Assert.Equal(1920, bitmap.Width);
                Assert.Equal(1080, bitmap.Height);
            }

            var overview = manifest.Files.Single(file => file.Purpose == "overview");
            var fallback = manifest.Files.Single(file => file.Purpose == "fallback");
            Assert.Equal(overview.Sha256, fallback.Sha256);
            Assert.Equal(0, fallback.DurationSeconds);
            Assert.Equal(10, overview.DurationSeconds);
            Assert.DoesNotContain(manifest.Files, file => file.Purpose == "trend");
            Assert.False(File.Exists(Path.Combine(output, "slide-02-trend.jpg")));
            Assert.All(
                manifest.Files.Where(file => file.Purpose == "comments"),
                file => Assert.Equal(30, file.DurationSeconds));
        }
        finally
        {
            Directory.Delete(output, recursive: true);
        }
    }

    [Fact]
    public async Task Manifest_ContainsOnlyTechnicalMetadata()
    {
        var output = CreateTemporaryDirectory();
        try
        {
            using var generator = new OfflinePackageGenerator(LogoPath());
            var snapshot = CreateSnapshot();

            await generator.GenerateAsync(snapshot, output);
            var manifestJson = await File.ReadAllTextAsync(Path.Combine(output, "manifest.json"));

            Assert.DoesNotContain(snapshot.LatestComments[0].Text, manifestJson);
            Assert.DoesNotContain("surveyResponseId", manifestJson, StringComparison.OrdinalIgnoreCase);
            var manifest = JsonSerializer.Deserialize<OfflinePackageManifest>(
                manifestJson,
                new JsonSerializerOptions(JsonSerializerDefaults.Web));
            Assert.NotNull(manifest);
        }
        finally
        {
            Directory.Delete(output, recursive: true);
        }
    }

    [Theory]
    [InlineData(1279, 1080, 30, 92)]
    [InlineData(1920, 719, 30, 92)]
    [InlineData(1920, 1080, 19, 92)]
    [InlineData(1920, 1080, 61, 92)]
    [InlineData(1920, 1080, 30, 79)]
    [InlineData(1920, 1080, 30, 101)]
    public void Constructor_RejectsIncompatibleOutputOptions(
        int width,
        int height,
        int duration,
        int quality)
    {
        var options = new OfflinePackageOptions
        {
            Width = width,
            Height = height,
            CommentsDurationSeconds = duration,
            JpegQuality = quality
        };

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new OfflinePackageGenerator(LogoPath(), options));
    }

    private static DashboardSnapshot CreateSnapshot() => new(
        4238,
        9.42m,
        9.35m,
        91.8m,
        312,
        [
            new(new DateOnly(2026, 3, 1), 628, 9.08m, 88.2m),
            new(new DateOnly(2026, 4, 1), 671, 9.17m, 89.5m),
            new(new DateOnly(2026, 5, 1), 702, 9.21m, 90.1m),
            new(new DateOnly(2026, 6, 1), 744, 9.26m, 90.9m),
            new(new DateOnly(2026, 7, 1), 781, 9.31m, 91.4m),
            new(new DateOnly(2026, 8, 1), 312, 9.39m, 92.3m)
        ],
        [
            new(Guid.NewGuid(), "Equipe excelente, cuidadosa e muito atenciosa.", new DateTime(2026, 8, 1, 10, 30, 0), "Dra. Ana Exemplo", "Paciente 01 Exemplo", 10, 10),
            new(Guid.NewGuid(), "Atendimento profissional e muito acolhedor.", new DateTime(2026, 8, 1, 9, 15, 0), "Dr. Bruno Exemplo", "Paciente 02 Exemplo", 9, 10),
            new(Guid.NewGuid(), "Fui muito bem atendida e me senti acolhida.", new DateTime(2026, 7, 31, 17, 20, 0), "Dra. Carla Exemplo", "Paciente 03 Exemplo", 10, 9),
            new(Guid.NewGuid(), "Profissionais atenciosos e atendimento excelente.", new DateTime(2026, 7, 31, 16, 10, 0), "Dr. Diego Exemplo", "Paciente 04 Exemplo", 9, 9),
            new(Guid.NewGuid(), "Equipe maravilhosa e muito prestativa.", new DateTime(2026, 7, 31, 15, 0, 0), "Dra. Elisa Exemplo", "Paciente 05 Exemplo", 10, 10)
        ],
        new DateTimeOffset(2026, 8, 1, 16, 50, 0, TimeSpan.FromHours(-3)));

    private static string LogoPath() =>
        Path.Combine(AppContext.BaseDirectory, "assets", "brand", "master-health-logo.png");

    private static string CreateTemporaryDirectory()
    {
        var path = Path.Combine(Path.GetTempPath(), $"master-health-play-{Guid.NewGuid():N}");
        Directory.CreateDirectory(path);
        return path;
    }

    private static async Task<string> Sha256Async(string path)
    {
        await using var stream = File.OpenRead(path);
        return Convert.ToHexString(await SHA256.HashDataAsync(stream));
    }
}
