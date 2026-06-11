using PixelWorlds.BotGuard.Models;

namespace PixelWorlds.BotGuard.Rules;

public sealed class EconomyNetworkRule : IBotRule
{
    public string Name => "economy_funnel_network";
    public double MaxPoints => 20;

    public RuleResult Evaluate(AnalysisContext context)
    {
        var f = context.Features;
        var points = 0.0;
        if (f.InboundTransfersFromFreshAccounts >= 5) points += 9;
        else if (f.InboundTransfersFromFreshAccounts >= 3) points += 6;
        else if (f.InboundTransfersFromFreshAccounts >= 2) points += 3;

        if (f.InboundEstimatedValueFromFreshAccounts >= 100_000) points += 6;
        else if (f.InboundEstimatedValueFromFreshAccounts >= 25_000) points += 4;
        else if (f.InboundEstimatedValueFromFreshAccounts >= 5_000) points += 2;

        if (f.AverageSourceSuspicionScore >= 70) points += 5;
        else if (f.AverageSourceSuspicionScore >= 50) points += 3;

        if (points <= 0) return RuleHelpers.None(Name, MaxPoints);

        return RuleHelpers.Hit(Name, points, MaxPoints,
            "Account receives resources from multiple fresh or previously suspicious accounts.",
            new Dictionary<string, object>
            {
                ["inboundTransfersFromFreshAccounts"] = f.InboundTransfersFromFreshAccounts,
                ["inboundEstimatedValueFromFreshAccounts"] = Math.Round(f.InboundEstimatedValueFromFreshAccounts, 2),
                ["averageSourceSuspicionScore"] = Math.Round(f.AverageSourceSuspicionScore, 2)
            });
    }
}
