namespace PixelWorlds.BotGuard.Options;

public sealed record BotGuardOptions
{
    public double MonitorThreshold { get; init; } = 30;
    public double ModeratorReviewThreshold { get; init; } = 60;
    public double SoftRestrictionThreshold { get; init; } = 80;
    public int MinimumEventsForBehaviorRules { get; init; } = 80;
    public int MinimumMovementEventsForPathRules { get; init; } = 35;
    public int MinimumFishingSamples { get; init; } = 25;
    public double FreshAccountHours { get; init; } = 72;
    public long DefaultAnalysisWindowMs { get; init; } = 4 * 60 * 60 * 1000L;
}
