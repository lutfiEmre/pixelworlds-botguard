using PixelWorlds.BotGuard.Models;

namespace PixelWorlds.BotGuard.Rules;

public sealed class TrustedReportsRule : IBotRule
{
    public string Name => "trusted_player_reports";
    public double MaxPoints => 8;

    public RuleResult Evaluate(AnalysisContext context)
    {
        var f = context.Features;
        var points = 0.0;
        if (f.DistinctReporters >= 8 && f.TrustedReportScore >= 8) points = 8;
        else if (f.DistinctReporters >= 4 && f.TrustedReportScore >= 4) points = 5;
        else if (f.DistinctReporters >= 2 && f.TrustedReportScore >= 2) points = 2;

        if (points <= 0) return RuleHelpers.None(Name, MaxPoints);

        return RuleHelpers.Hit(Name, points, MaxPoints,
            "Multiple distinct players reported similar suspicious behavior. Reports only prioritize review; they do not prove botting.",
            new Dictionary<string, object>
            {
                ["distinctReporters"] = f.DistinctReporters,
                ["trustedReportScore"] = Math.Round(f.TrustedReportScore, 2)
            });
    }
}
