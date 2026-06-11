using PixelWorlds.BotGuard.Models;
using PixelWorlds.BotGuard.Options;
using PixelWorlds.BotGuard.Services;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

var options = builder.Configuration.GetSection("BotGuard").Get<BotGuardOptions>() ?? new BotGuardOptions();
builder.Services.AddSingleton(options);
builder.Services.AddSingleton<IEventBuffer, InMemoryEventBuffer>();
builder.Services.AddSingleton<BotScoringEngine>();
builder.Services.ConfigureHttpJsonOptions(o =>
{
    o.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "PixelWorlds.BotGuard.Api" }));

app.MapPost("/events", (PlayerEvent playerEvent, IEventBuffer buffer) =>
{
    buffer.AddEvent(playerEvent);
    return Results.Accepted($"/players/{playerEvent.PlayerId}/analysis", new { stored = true });
});

app.MapPost("/transfers", (EconomyTransfer transfer, IEventBuffer buffer) =>
{
    buffer.AddTransfer(transfer);
    return Results.Accepted(null, new { stored = true });
});

app.MapPost("/reports", (PlayerReport report, IEventBuffer buffer) =>
{
    buffer.AddReport(report);
    return Results.Accepted($"/players/{report.ReportedPlayerId}/analysis", new { stored = true });
});

app.MapPost("/analyze", (AnalysisRequest request, BotScoringEngine engine) =>
{
    return Results.Ok(engine.Analyze(request));
});

app.MapGet("/players/{playerId}/analysis", (string playerId, int? hours, IEventBuffer buffer, BotScoringEngine engine) =>
{
    var window = TimeSpan.FromHours(Math.Clamp(hours ?? 4, 1, 24));
    var request = buffer.BuildRequest(playerId, window);
    return Results.Ok(engine.Analyze(request));
});

app.Run();
