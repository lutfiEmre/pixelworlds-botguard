using PixelWorlds.BotGuard.Models;
using PixelWorlds.BotGuard.Options;

namespace PixelWorlds.BotGuard.Rules;

public sealed class MovementLoopRule : IBotRule
{
    private readonly BotGuardOptions _options;
    public string Name => "movement_loop_entropy";
    public double MaxPoints => 18;

    public MovementLoopRule(BotGuardOptions options) => _options = options;

    public RuleResult Evaluate(AnalysisContext context)
    {
        var f = context.Features;
        if (f.MovementEvents < _options.MinimumMovementEventsForPathRules)
            return RuleHelpers.None(Name, MaxPoints, "Not enough movement events for path-loop analysis.");

        var points = 0.0;
        if (f.RepeatedPathRatio01 > 0.55) points += 10;
        else if (f.RepeatedPathRatio01 > 0.35) points += 7;
        else if (f.RepeatedPathRatio01 > 0.20) points += 4;

        if (f.MovementEntropy01 < 0.35) points += 6;
        else if (f.MovementEntropy01 < 0.50) points += 4;

        if (points <= 0) return RuleHelpers.None(Name, MaxPoints);

        return RuleHelpers.Hit(Name, points, MaxPoints,
            "Movement contains repeated path fragments and low directional variety.",
            new Dictionary<string, object>
            {
                ["movementEvents"] = f.MovementEvents,
                ["repeatedPathRatio01"] = Math.Round(f.RepeatedPathRatio01, 4),
                ["movementEntropy01"] = Math.Round(f.MovementEntropy01, 4)
            });
    }
}
