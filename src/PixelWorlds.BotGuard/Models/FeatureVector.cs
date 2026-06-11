namespace PixelWorlds.BotGuard.Models;

public sealed record FeatureVector
{
    public required string PlayerId { get; init; }
    public int TotalEvents { get; init; }
    public int MovementEvents { get; init; }
    public int RepeatedActionEvents { get; init; }
    public double DurationSeconds { get; init; }
    public double ActionsPerMinute { get; init; }
    public double TimingCoefficientOfVariation { get; init; }
    public double TimingEntropy01 { get; init; }
    public double MovementEntropy01 { get; init; }
    public double RepeatedPathRatio01 { get; init; }
    public double LongBreakRatio01 { get; init; }
    public double FishingPerfectReactionRatio01 { get; init; }
    public int FishingReactionSamples { get; init; }
    public double DuplicateChatRatio01 { get; init; }
    public int UniqueWorldCount { get; init; }
    public int DistinctReporters { get; init; }
    public double TrustedReportScore { get; init; }
    public int InboundTransfersFromFreshAccounts { get; init; }
    public double InboundEstimatedValueFromFreshAccounts { get; init; }
    public double AverageSourceSuspicionScore { get; init; }
}
