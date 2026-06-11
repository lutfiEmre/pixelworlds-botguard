using PixelWorlds.BotGuard.Models;

namespace PixelWorlds.BotGuard.Rules;

public sealed class SessionEnduranceRule : IBotRule
{
    public string Name => "long_session_without_human_breaks";
    public double MaxPoints => 14;

    public RuleResult Evaluate(AnalysisContext context)
    {
        var f = context.Features;
        var hours = f.DurationSeconds / 3600.0;

        var points = 0.0;
        if (hours >= 3 && f.LongBreakRatio01 < 0.02 && f.RepeatedActionEvents >= 250) points += 10;
        else if (hours >= 2 && f.LongBreakRatio01 < 0.03 && f.RepeatedActionEvents >= 160) points += 7;
        else if (hours >= 1 && f.LongBreakRatio01 < 0.01 && f.RepeatedActionEvents >= 120) points += 4;

        if (f.ActionsPerMinute > 55 && hours >= 1) points += 4;

        if (points <= 0) return RuleHelpers.None(Name, MaxPoints);

        return RuleHelpers.Hit(Name, points, MaxPoints,
            "Long high-throughput gameplay window contains very few natural breaks.",
            new Dictionary<string, object>
            {
                ["durationHours"] = Math.Round(hours, 2),
                ["longBreakRatio01"] = Math.Round(f.LongBreakRatio01, 4),
                ["repeatedActionEvents"] = f.RepeatedActionEvents,
                ["actionsPerMinute"] = Math.Round(f.ActionsPerMinute, 2)
            });
    }
}
