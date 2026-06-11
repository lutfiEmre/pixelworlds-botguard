namespace PixelWorlds.BotGuard.Models;

public sealed record RuleResult(
    string RuleName,
    double Points,
    double MaxPoints,
    string Reason,
    IReadOnlyDictionary<string, object> Evidence
);
