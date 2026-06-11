namespace PixelWorlds.BotGuard.Models;

public sealed record AnalysisRequest(
    string PlayerId,
    IReadOnlyList<PlayerEvent> Events,
    IReadOnlyList<EconomyTransfer>? Transfers = null,
    IReadOnlyList<PlayerReport>? Reports = null,
    long? NowUnixMs = null
);
