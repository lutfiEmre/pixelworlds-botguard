using PixelWorlds.BotGuard.Models;
using PixelWorlds.BotGuard.Options;

namespace PixelWorlds.BotGuard.Rules;

public sealed class FishingReactionRule : IBotRule
{
    private readonly BotGuardOptions _options;
    public string Name => "fishing_reaction_precision";
    public double MaxPoints => 18;

    public FishingReactionRule(BotGuardOptions options) => _options = options;

    public RuleResult Evaluate(AnalysisContext context)
    {
        var f = context.Features;
        if (f.FishingReactionSamples < _options.MinimumFishingSamples)
            return RuleHelpers.None(Name, MaxPoints, "Not enough fishing reaction samples.");

        var points = 0.0;
        if (f.FishingPerfectReactionRatio01 > 0.85) points += 14;
        else if (f.FishingPerfectReactionRatio01 > 0.70) points += 10;
        else if (f.FishingPerfectReactionRatio01 > 0.55) points += 6;

        if (points <= 0) return RuleHelpers.None(Name, MaxPoints);

        return RuleHelpers.Hit(Name, points, MaxPoints,
            "Fishing reactions are concentrated in an unusually narrow low-latency band.",
            new Dictionary<string, object>
            {
                ["fishingReactionSamples"] = f.FishingReactionSamples,
                ["perfectReactionRatio01"] = Math.Round(f.FishingPerfectReactionRatio01, 4)
            });
    }
}
