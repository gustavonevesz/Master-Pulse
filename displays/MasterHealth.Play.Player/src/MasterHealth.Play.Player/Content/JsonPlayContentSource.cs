using System.Text.Json;
using MasterPulse.Application.Play;

namespace MasterHealth.Play.Player.Content;

public sealed class JsonPlayContentSource(string filePath) : IPlayContentSource
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<IReadOnlyCollection<RawPlayContentItem>> GetContentAsync(
        CancellationToken cancellationToken)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException("O catálogo de conteúdo do Player não foi encontrado.", filePath);

        await using var stream = File.OpenRead(filePath);
        return await JsonSerializer.DeserializeAsync<RawPlayContentItem[]>(
                   stream,
                   JsonOptions,
                   cancellationToken)
               ?? [];
    }
}
