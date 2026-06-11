using PixelWorlds.BotGuard.Features;
using PixelWorlds.BotGuard.Models;
using PixelWorlds.BotGuard.Options;
using PixelWorlds.BotGuard.Rules;

namespace PixelWorlds.BotGuard.Services;

public sealed class BotScoringEngine
{
    private readonly BotGuardOptions _options;
    private readonly FeatureExtractor _featureExtractor;
    private readonly IReadOnlyList<IBotRule> _rules;

    public BotScoringEngine(BotGuardOptions? options = null)
    {
        _options = options ?? new BotGuardOptions();
        _featureExtractor = new FeatureExtractor(_options);
        _rules = new IBotRule[]
        {
            new ActionTimingConsistencyRule(_options),
            new MovementLoopRule(_options),
            new FishingReactionRule(_options),
            new SessionEnduranceRule(),
            new EconomyNetworkRule(),
            new ChatSpamRule(),
            new TrustedReportsRule()
        };
    }

    public DetectionResult Analyze(AnalysisRequest request)
    {
        var now = request.NowUnixMs.HasValue
            ? DateTimeOffset.FromUnixTimeMilliseconds(request.NowUnixMs.Value)
            : DateTimeOffset.UtcNow;

        var features = _featureExtractor.Extract(
            request.PlayerId,
            request.Events,
            request.Transfers ?? Array.Empty<EconomyTransfer>(),
            request.Reports ?? Array.Empty<PlayerReport>());

        var context = new AnalysisContext(
            request.PlayerId,
            request.Events.Where(e => e.PlayerId == request.PlayerId).OrderBy(e => e.UnixMs).ToArray(),
            request.Transfers ?? Array.Empty<EconomyTransfer>(),
            request.Reports ?? Array.Empty<PlayerReport>(),
            features,
            now);

        var ruleResults = _rules.Select(rule => rule.Evaluate(context)).ToArray();
        var score = Math.Clamp(ruleResults.Sum(r => r.Points), 0, 100);
        var level = GetLevel(score);
        var recommendation = GetRecommendation(level);

        return new DetectionResult(
            request.PlayerId,
            Math.Round(score, 2),
            level,
            recommendation,
            features,
            ruleResults,
            now);
    }

    private string GetLevel(double score)
    {
        if (score >= _options.SoftRestrictionThreshold) return "SoftRestriction";
        if (score >= _options.ModeratorReviewThreshold) return "ModeratorReview";
        if (score >= _options.MonitorThreshold) return "Monitor";
        return "Normal";
    }

    private static string GetRecommendation(string level) => level switch
    {
        "SoftRestriction" => "Temporarily limit high-risk actions and send the case to human moderation with evidence.",
        "ModeratorReview" => "Send to moderator review queue with rule evidence and recent event samples.",
        "Monitor" => "Keep silently monitoring; do not punish yet.",
        _ => "No action. Keep normal logging."
    };
}
