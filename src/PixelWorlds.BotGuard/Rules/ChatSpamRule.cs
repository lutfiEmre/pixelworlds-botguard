using PixelWorlds.BotGuard.Models;

namespace PixelWorlds.BotGuard.Rules;

public sealed class ChatSpamRule : IBotRule
{
    public string Name => "duplicate_chat_or_dm_spam";
    public double MaxPoints => 10;

    public RuleResult Evaluate(AnalysisContext context)
    {
        var f = context.Features;
        var points = 0.0;
        if (f.DuplicateChatRatio01 > 0.80) points = 10;
        else if (f.DuplicateChatRatio01 > 0.60) points = 7;
        else if (f.DuplicateChatRatio01 > 0.40) points = 4;

        if (points <= 0) return RuleHelpers.None(Name, MaxPoints);

        return RuleHelpers.Hit(Name, points, MaxPoints,
            "Chat messages contain repeated content hashes in the analysis window.",
            new Dictionary<string, object>
            {
                ["duplicateChatRatio01"] = Math.Round(f.DuplicateChatRatio01, 4)
            });
    }
}
