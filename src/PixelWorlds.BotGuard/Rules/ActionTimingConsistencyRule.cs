using PixelWorlds.BotGuard.Models;
using PixelWorlds.BotGuard.Options;

namespace PixelWorlds.BotGuard.Rules;

public sealed class ActionTimingConsistencyRule : IBotRule
{
    private readonly BotGuardOptions _options;
    public string Name => "action_timing_consistency";
    public double MaxPoints => 25;

    public ActionTimingConsistencyRule(BotGuardOptions options) => _options = options;

    public RuleResult Evaluate(AnalysisContext context)
    {
        var f = context.Features;
        if (f.RepeatedActionEvents < _options.MinimumEventsForBehaviorRules)
            return RuleHelpers.None(Name, MaxPoints, "Not enough repeated gameplay actions for a reliable timing decision.");

        var points = 0.0;
        if (f.TimingCoefficientOfVariation < 0.06) points += 14;
        else if (f.TimingCoefficientOfVariation < 0.10) points += 10;
        else if (f.TimingCoefficientOfVariation < 0.16) points += 6;

        if (f.TimingEntropy01 < 0.25) points += 8;
        else if (f.TimingEntropy01 < 0.40) points += 5;

        if (f.ActionsPerMinute > 45) points += 3;

        if (points <= 0) return RuleHelpers.None(Name, MaxPoints);

        return RuleHelpers.Hit(Name, points, MaxPoints,
            "Repeated gameplay actions have unusually consistent timing. Review together with other signals, not alone.",
            new Dictionary<string, object>
            {
                ["repeatedActionEvents"] = f.RepeatedActionEvents,
                ["timingCoefficientOfVariation"] = Math.Round(f.TimingCoefficientOfVariation, 4),
                ["timingEntropy01"] = Math.Round(f.TimingEntropy01, 4),
                ["actionsPerMinute"] = Math.Round(f.ActionsPerMinute, 2)
            });
    }
}
