using PixelWorlds.BotGuard.Models;

namespace PixelWorlds.BotGuard.Rules;

internal static class RuleHelpers
{
    public static RuleResult None(string name, double maxPoints, string reason = "No suspicious signal found.")
        => new(name, 0, maxPoints, reason, new Dictionary<string, object>());

    public static RuleResult Hit(string name, double points, double maxPoints, string reason, IReadOnlyDictionary<string, object> evidence)
        => new(name, Math.Clamp(points, 0, maxPoints), maxPoints, reason, evidence);
}
