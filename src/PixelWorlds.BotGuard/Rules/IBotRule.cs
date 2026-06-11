using PixelWorlds.BotGuard.Models;

namespace PixelWorlds.BotGuard.Rules;

public interface IBotRule
{
    string Name { get; }
    double MaxPoints { get; }
    RuleResult Evaluate(AnalysisContext context);
}
