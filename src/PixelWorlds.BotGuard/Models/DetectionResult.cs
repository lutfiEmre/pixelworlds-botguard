namespace PixelWorlds.BotGuard.Models;

public sealed record DetectionResult(
    string PlayerId,
    double Score,
    string Level,
    string Recommendation,
    FeatureVector Features,
    IReadOnlyList<RuleResult> RuleResults,
    DateTimeOffset GeneratedAtUtc
);
