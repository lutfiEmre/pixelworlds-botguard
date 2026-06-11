namespace PixelWorlds.BotGuard.Models;

public sealed record PlayerEvent(
    string PlayerId,
    string SessionId,
    string WorldId,
    GameAction Action,
    long UnixMs,
    int? X = null,
    int? Y = null,
    string? TargetId = null,
    IReadOnlyDictionary<string, string>? Meta = null
);
