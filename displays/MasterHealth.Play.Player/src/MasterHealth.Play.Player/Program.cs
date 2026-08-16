using System.Text.Json.Serialization;
using MasterHealth.Play.Player.Content;
using MasterPulse.Application.Play;

var builder = WebApplication.CreateBuilder(args);
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddSingleton<IPlayContentSource>(_ =>
    new JsonPlayContentSource(Path.Combine(
        builder.Environment.ContentRootPath,
        "Content",
        "reception-content.json")));
builder.Services.AddSingleton<PlayContentCatalogService>();

var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/player/playlist", async (
    PlayContentCatalogService catalogService,
    CancellationToken cancellationToken) =>
    Results.Ok(await catalogService.GetAsync(cancellationToken)));

app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

app.Run();
