using System.Globalization;
using MasterPulse.Application.Dashboard;
using SkiaSharp;

namespace MasterHealth.Play.Offline.Generator;

public sealed class FullHdSlideRenderer : IDisposable
{
    private static readonly SKColor Background = SKColor.Parse("#07191D");
    private static readonly SKColor Surface = SKColor.Parse("#0E2B30");
    private static readonly SKColor SurfaceStrong = SKColor.Parse("#12383E");
    private static readonly SKColor Primary = SKColor.Parse("#F7FFFF");
    private static readonly SKColor Secondary = SKColor.Parse("#B8D7D9");
    private static readonly SKColor Accent = SKColor.Parse("#79E6E2");
    private static readonly SKColor AccentMuted = SKColor.Parse("#24565A");
    private static readonly CultureInfo Portuguese = CultureInfo.GetCultureInfo("pt-BR");

    private readonly OfflinePackageOptions _options;
    private readonly SKBitmap _logo;
    private readonly SKTypeface _regularTypeface;
    private readonly SKTypeface _boldTypeface;
    private bool _disposed;

    public FullHdSlideRenderer(string logoPath, OfflinePackageOptions options)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(logoPath);
        if (!File.Exists(logoPath))
            throw new FileNotFoundException("Logo da Master Health não encontrada.", logoPath);

        _options = options;
        _logo = SKBitmap.Decode(logoPath) ??
            throw new InvalidDataException("A logo da Master Health não é um PNG válido.");
        _regularTypeface = SKTypeface.FromFamilyName("Segoe UI") ?? SKTypeface.Default;
        _boldTypeface = SKTypeface.FromFamilyName("Segoe UI", SKFontStyle.Bold) ?? SKTypeface.Default;
    }

    public void Render(string path, Action<SKCanvas> draw)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        var info = new SKImageInfo(_options.Width, _options.Height, SKColorType.Rgb888x, SKAlphaType.Opaque);
        using var surface = SKSurface.Create(info) ?? throw new InvalidOperationException("Não foi possível criar a tela Full HD.");
        var canvas = surface.Canvas;
        DrawBackground(canvas);
        draw(canvas);
        DrawFooter(canvas);
        canvas.Flush();

        using var image = surface.Snapshot();
        using var data = image.Encode(SKEncodedImageFormat.Jpeg, _options.JpegQuality) ??
            throw new InvalidOperationException("Não foi possível codificar a tela em JPEG.");
        using var output = File.Create(path);
        data.SaveTo(output);
    }

    public void DrawOverview(SKCanvas canvas, DashboardSnapshot snapshot)
    {
        DrawHeader(canvas, "Experiência do paciente", "Indicadores gerais");
        DrawMetricCard(canvas, new SKRect(90, 325, 500, 735), "AVALIAÇÕES", snapshot.TotalResponses.ToString("N0", Portuguese), "respostas válidas");
        DrawMetricCard(canvas, new SKRect(540, 325, 950, 735), "ENFERMAGEM", FormatScore(snapshot.AverageNursingScore), "média de 0 a 10");
        DrawMetricCard(canvas, new SKRect(990, 325, 1400, 735), "ATENDIMENTO MÉDICO", FormatScore(snapshot.AverageMedicalScore), "média de 0 a 10");
        DrawMetricCard(canvas, new SKRect(1440, 325, 1830, 735), "NOTAS ALTAS", FormatPercentage(snapshot.PositiveScorePercentage), "duas notas de 8 a 10", emphasized: true);
        DrawText(canvas, "Cuidado percebido em cada atendimento", 90, 850, 42, Primary, bold: true);
        DrawText(canvas, $"{snapshot.ResponsesThisMonth:N0} novas avaliações neste mês", 90, 915, 30, Secondary);
    }

    public void DrawTrend(SKCanvas canvas, DashboardSnapshot snapshot)
    {
        DrawHeader(canvas, "Evolução da satisfação", "Média combinada de enfermagem e atendimento médico");
        var chart = new SKRect(140, 325, 1780, 860);
        using var gridPaint = Paint(AccentMuted, 2);
        using var linePaint = Paint(Accent, 8, SKPaintStyle.Stroke);
        linePaint.StrokeCap = SKStrokeCap.Round;
        linePaint.StrokeJoin = SKStrokeJoin.Round;

        for (var score = 0; score <= 10; score += 2)
        {
            var y = chart.Bottom - score / 10f * chart.Height;
            canvas.DrawLine(chart.Left, y, chart.Right, y, gridPaint);
            DrawText(canvas, score.ToString(Portuguese), chart.Left - 65, y + 10, 24, Secondary);
        }

        var points = snapshot.SatisfactionTrend;
        if (points.Count == 0 || points.All(point => point.AverageScore is null))
        {
            DrawCenteredText(canvas, "Ainda não há dados suficientes para a evolução.", chart.MidX, chart.MidY, 38, Secondary);
            return;
        }

        var step = points.Count == 1 ? 0f : chart.Width / (points.Count - 1);
        using var pathBuilder = new SKPathBuilder();
        var started = false;
        for (var index = 0; index < points.Count; index++)
        {
            var point = points[index];
            var x = points.Count == 1 ? chart.MidX : chart.Left + step * index;
            DrawCenteredText(canvas, point.Month.ToString("MMM", Portuguese).TrimEnd('.').ToUpper(Portuguese), x, chart.Bottom + 64, 25, Secondary);
            if (point.AverageScore is null)
                continue;

            var y = chart.Bottom - (float)(point.AverageScore.Value / 10m) * chart.Height;
            if (!started)
            {
                pathBuilder.MoveTo(x, y);
                started = true;
            }
            else
            {
                pathBuilder.LineTo(x, y);
            }
        }

        using var path = pathBuilder.Detach();
        canvas.DrawPath(path, linePaint);
        for (var index = 0; index < points.Count; index++)
        {
            var point = points[index];
            if (point.AverageScore is null)
                continue;
            var x = points.Count == 1 ? chart.MidX : chart.Left + step * index;
            var y = chart.Bottom - (float)(point.AverageScore.Value / 10m) * chart.Height;
            using var dotPaint = Paint(Primary, 1);
            canvas.DrawCircle(x, y, 13, dotPaint);
            DrawCenteredText(canvas, FormatScore(point.AverageScore.Value), x, y - 38, 27, Primary, bold: true);
        }
    }

    public void DrawComments(
        SKCanvas canvas,
        IReadOnlyList<PublishedCommentDto> comments,
        int pageNumber,
        int totalPages)
    {
        DrawHeader(canvas, "O que nossos pacientes dizem", "Experiências compartilhadas com a Master Health");
        if (comments.Count == 0)
        {
            DrawCenteredText(canvas, "Novos depoimentos positivos aparecerão aqui.", _options.Width / 2f, 580, 42, Secondary);
            return;
        }

        const float cardWidth = 400;
        const float cardHeight = 600;
        const float gap = 32;
        const float top = 280;
        var totalWidth = comments.Count * cardWidth + (comments.Count - 1) * gap;
        var startX = (_options.Width - totalWidth) / 2f;

        for (var index = 0; index < comments.Count; index++)
        {
            var left = startX + index * (cardWidth + gap);
            DrawCommentCard(
                canvas,
                new SKRect(left, top, left + cardWidth, top + cardHeight),
                comments[index]);
        }

        if (totalPages > 1)
            DrawCenteredText(canvas, $"{pageNumber} / {totalPages}", _options.Width / 2f, 970, 22, Secondary);
    }

    private void DrawBackground(SKCanvas canvas)
    {
        canvas.Clear(Background);
        using var glowPaint = Paint(SKColor.Parse("#0D363B"), 1);
        canvas.DrawCircle(_options.Width - 100, 30, 440, glowPaint);
        using var accentPaint = Paint(Accent, 1);
        canvas.DrawRect(0, 0, 18, _options.Height, accentPaint);
    }

    private void DrawHeader(SKCanvas canvas, string title, string subtitle)
    {
        canvas.DrawBitmap(
            _logo,
            new SKRect(78, 42, 238, 202),
            new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.None),
            null);
        DrawText(canvas, "MASTER HEALTH", 285, 100, 28, Accent, bold: true);
        DrawText(canvas, title, 285, 160, 54, Primary, bold: true);
        DrawText(canvas, subtitle, 285, 207, 26, Secondary);
    }

    private void DrawFooter(SKCanvas canvas)
    {
        DrawText(canvas, "PAINEL DE EXPERIÊNCIA DO PACIENTE", 90, _options.Height - 45, 20, Secondary);
        DrawText(canvas, "MASTER HEALTH", _options.Width - 275, _options.Height - 45, 20, Accent, bold: true);
    }

    private void DrawMetricCard(SKCanvas canvas, SKRect rect, string label, string value, string detail, bool emphasized = false)
    {
        using var cardPaint = Paint(emphasized ? SurfaceStrong : Surface, 1);
        canvas.DrawRoundRect(rect, 34, 34, cardPaint);
        if (emphasized)
        {
            using var border = Paint(Accent, 4, SKPaintStyle.Stroke);
            canvas.DrawRoundRect(rect, 34, 34, border);
        }
        DrawText(canvas, label, rect.Left + 38, rect.Top + 75, 21, emphasized ? Accent : Secondary, bold: true);
        DrawText(canvas, value, rect.Left + 38, rect.Top + 235, value.Length > 5 ? 70 : 92, Primary, bold: true);
        DrawText(canvas, detail, rect.Left + 38, rect.Bottom - 55, 23, Secondary);
    }

    private void DrawCommentCard(
        SKCanvas canvas,
        SKRect rect,
        PublishedCommentDto comment)
    {
        using var cardPaint = Paint(Surface, 1);
        canvas.DrawRoundRect(rect, 32, 32, cardPaint);

        DrawScoreBadge(
            canvas,
            new SKRect(rect.Left + 28, rect.Top + 26, rect.Left + 194, rect.Top + 112),
            "ENFERMAGEM",
            comment.NursingScore);
        DrawScoreBadge(
            canvas,
            new SKRect(rect.Left + 206, rect.Top + 26, rect.Right - 28, rect.Top + 112),
            "MÉDICO",
            comment.MedicalScore);

        var commentSize = comment.Text.Length switch
        {
            <= 110 => 31,
            <= 190 => 27,
            _ => 24
        };
        DrawWrappedText(
            canvas,
            comment.Text,
            rect.Left + 38,
            rect.Top + 165,
            rect.Width - 76,
            commentSize,
            1.28f,
            Primary,
            10);

        DrawSingleLineFittedText(
            canvas,
            "Profissional: " + comment.ProfessionalName,
            rect.Left + 38,
            rect.Bottom - 66,
            rect.Width - 76,
            20,
            15,
            Accent,
            bold: true);
        DrawSingleLineFittedText(
            canvas,
            "Paciente: " + comment.PatientDisplayName,
            rect.Left + 38,
            rect.Bottom - 32,
            rect.Width - 76,
            17,
            14,
            Secondary,
            bold: true);
    }

    private void DrawScoreBadge(
        SKCanvas canvas,
        SKRect rect,
        string label,
        int score)
    {
        using var background = Paint(SurfaceStrong, 1);
        using var border = Paint(AccentMuted, 2, SKPaintStyle.Stroke);
        canvas.DrawRoundRect(rect, 18, 18, background);
        canvas.DrawRoundRect(rect, 18, 18, border);
        DrawCenteredText(canvas, label, rect.MidX, rect.Top + 25, 12, Secondary, bold: true);
        DrawCenteredText(canvas, score.ToString(Portuguese), rect.MidX, rect.Top + 66, 36, Primary, bold: true);
    }

    private void DrawSingleLineFittedText(
        SKCanvas canvas,
        string text,
        float x,
        float y,
        float maxWidth,
        float preferredSize,
        float minimumSize,
        SKColor color,
        bool bold)
    {
        using var font = TextFont(preferredSize, bold);
        using var paint = TextPaint(color);
        while (font.Size > minimumSize && font.MeasureText(text, paint) > maxWidth)
            font.Size -= 1;

        var displayText = text;
        while (displayText.Length > 1 && font.MeasureText(displayText + "…", paint) > maxWidth)
            displayText = displayText[..^1];

        if (displayText.Length < text.Length)
            displayText = displayText.TrimEnd() + "…";

        canvas.DrawText(displayText, x, y, SKTextAlign.Left, font, paint);
    }

    private void DrawWrappedText(SKCanvas canvas, string text, float x, float y, float maxWidth, float size, float lineHeight, SKColor color, int maxLines)
    {
        using var font = TextFont(size, false);
        using var paint = TextPaint(color);
        var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var lines = new List<string>();
        var current = string.Empty;
        foreach (var word in words)
        {
            var candidate = current.Length == 0 ? word : $"{current} {word}";
            if (font.MeasureText(candidate, paint) <= maxWidth)
            {
                current = candidate;
                continue;
            }
            if (current.Length > 0)
                lines.Add(current);
            current = word;
        }
        if (current.Length > 0)
            lines.Add(current);

        if (lines.Count > maxLines)
        {
            lines = lines.Take(maxLines).ToList();
            var last = lines[^1];
            while (last.Length > 0 && font.MeasureText(last + "…", paint) > maxWidth)
                last = last[..^1];
            lines[^1] = last.TrimEnd() + "…";
        }

        for (var index = 0; index < lines.Count; index++)
            canvas.DrawText(lines[index], x, y + index * size * lineHeight, SKTextAlign.Left, font, paint);
    }

    private void DrawText(SKCanvas canvas, string text, float x, float y, float size, SKColor color, bool bold = false)
    {
        using var font = TextFont(size, bold);
        using var paint = TextPaint(color);
        canvas.DrawText(text, x, y, SKTextAlign.Left, font, paint);
    }

    private void DrawCenteredText(SKCanvas canvas, string text, float centerX, float y, float size, SKColor color, bool bold = false)
    {
        using var font = TextFont(size, bold);
        using var paint = TextPaint(color);
        canvas.DrawText(text, centerX, y, SKTextAlign.Center, font, paint);
    }

    private SKFont TextFont(float size, bool bold) => new(bold ? _boldTypeface : _regularTypeface, size)
    {
        Edging = SKFontEdging.SubpixelAntialias,
        Hinting = SKFontHinting.Full,
        Subpixel = true,
        Embolden = bold
    };

    private static SKPaint TextPaint(SKColor color) => new()
    {
        IsAntialias = true,
        Color = color
    };

    private static SKPaint Paint(SKColor color, float strokeWidth, SKPaintStyle style = SKPaintStyle.Fill) => new()
    {
        IsAntialias = true,
        Color = color,
        StrokeWidth = strokeWidth,
        Style = style
    };

    private static string FormatScore(decimal value) => value.ToString("0.00", Portuguese);
    private static string FormatPercentage(decimal value) => $"{value.ToString("0.#", Portuguese)}%";

    public void Dispose()
    {
        if (_disposed)
            return;
        _logo.Dispose();
        _regularTypeface.Dispose();
        if (!ReferenceEquals(_boldTypeface, _regularTypeface))
            _boldTypeface.Dispose();
        _disposed = true;
    }
}
