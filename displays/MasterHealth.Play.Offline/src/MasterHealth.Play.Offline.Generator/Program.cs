using System.Text.Json;
using MasterHealth.Play.Offline.Generator;
using MasterPulse.Application.Dashboard;

var arguments = args.ToList();
var snapshotPath = GetValue("--snapshot");
var outputPath = GetValue("--output") ?? Path.Combine(Environment.CurrentDirectory, "output");

if (snapshotPath is null || !File.Exists(snapshotPath))
{
    Console.Error.WriteLine("Uso: dotnet run -- --snapshot <snapshot.json> [--output <pasta>]");
    return 1;
}

var json = await File.ReadAllTextAsync(snapshotPath);
var snapshot = JsonSerializer.Deserialize<DashboardSnapshot>(json, new JsonSerializerOptions(JsonSerializerDefaults.Web))
    ?? throw new InvalidDataException("O snapshot informado é inválido.");
var logoPath = Path.Combine(AppContext.BaseDirectory, "assets", "brand", "master-health-logo.png");
using var generator = new OfflinePackageGenerator(logoPath);
var manifest = await generator.GenerateAsync(snapshot, Path.GetFullPath(outputPath));

Console.WriteLine($"Pacote {manifest.Version} gerado em {Path.GetFullPath(outputPath)}");
foreach (var file in manifest.Files)
    Console.WriteLine($"- {file.FileName} ({file.SizeBytes:N0} bytes)");
return 0;

string? GetValue(string name)
{
    var index = arguments.IndexOf(name);
    return index >= 0 && index + 1 < arguments.Count ? arguments[index + 1] : null;
}
