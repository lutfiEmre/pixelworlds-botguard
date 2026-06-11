namespace PixelWorlds.BotGuard.Models;

public sealed record AnalysisContext(
    string PlayerId,
    IReadOnlyList<PlayerEvent> Events,
    IReadOnlyList<EconomyTransfer> Transfers,
    IReadOnlyList<PlayerReport> Reports,
    FeatureVector Features,
    DateTimeOffset NowUtc
);
