namespace PixelWorlds.BotGuard.Models;

public sealed record PlayerReport(
    string ReporterPlayerId,
    string ReportedPlayerId,
    long UnixMs,
    string Reason,
    double ReporterTrustScore = 1.0
);
