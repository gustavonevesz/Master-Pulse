namespace MasterHealth.Play.Offline.Generator;

public sealed record OfflinePackageOptions
{
    public int Width { get; init; } = 1920;
    public int Height { get; init; } = 1080;
    public int SlideDurationSeconds { get; init; } = 12;
    public int JpegQuality { get; init; } = 92;

    internal void Validate()
    {
        if (Width < 1280)
            throw new ArgumentOutOfRangeException(nameof(Width), "A saída deve ter ao menos 1280 pixels de largura.");

        if (Height < 720)
            throw new ArgumentOutOfRangeException(nameof(Height), "A saída deve ter ao menos 720 pixels de altura.");

        if (SlideDurationSeconds is < 10 or > 15)
            throw new ArgumentOutOfRangeException(nameof(SlideDurationSeconds));

        if (JpegQuality is < 80 or > 100)
            throw new ArgumentOutOfRangeException(nameof(JpegQuality));
    }
}
