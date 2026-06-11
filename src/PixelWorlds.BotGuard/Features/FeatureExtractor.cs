using PixelWorlds.BotGuard.Models;
using PixelWorlds.BotGuard.Options;

namespace PixelWorlds.BotGuard.Features;

public sealed class FeatureExtractor
{
    private readonly BotGuardOptions _options;

    public FeatureExtractor(BotGuardOptions? options = null)
    {
        _options = options ?? new BotGuardOptions();
    }

    public FeatureVector Extract(
        string playerId,
        IReadOnlyList<PlayerEvent> rawEvents,
        IReadOnlyList<EconomyTransfer>? transfers = null,
        IReadOnlyList<PlayerReport>? reports = null)
    {
        var events = rawEvents
            .Where(e => e.PlayerId == playerId)
            .OrderBy(e => e.UnixMs)
            .ToArray();

        var first = events.FirstOrDefault()?.UnixMs ?? 0;
        var last = events.LastOrDefault()?.UnixMs ?? first;
        var durationSeconds = Math.Max(1, (last - first) / 1000.0);

        var repeatedActionEvents = events
            .Count(e => IsRepeatedGameplayAction(e.Action));

        var actionDeltasMs = BuildActionDeltas(events);
        var timingCv = FeatureMath.CoefficientOfVariation(actionDeltasMs);
        var timingEntropy = FeatureMath.NormalizedEntropy(actionDeltasMs.Select(v => (int)Math.Round(v / 50.0)));

        var movementEvents = events
            .Where(e => e.Action == GameAction.Move && e.X.HasValue && e.Y.HasValue)
            .ToArray();

        var movementDirections = BuildMovementDirections(movementEvents);
        var movementEntropy = FeatureMath.NormalizedEntropy(movementDirections);
        var repeatedPathRatio = CalculateRepeatedPathRatio(movementEvents);
        var longBreakRatio = CalculateLongBreakRatio(events, durationSeconds);

        var fishingReactions = ExtractFishingReactionMs(events);
        var perfectFishingRatio = fishingReactions.Count == 0
            ? 0
            : fishingReactions.Count(v => v >= 80 && v <= 220) / (double)fishingReactions.Count;

        var duplicateChatRatio = CalculateDuplicateChatRatio(events);
        var uniqueWorldCount = events.Select(e => e.WorldId).Where(v => !string.IsNullOrWhiteSpace(v)).Distinct().Count();

        var playerReports = (reports ?? Array.Empty<PlayerReport>())
            .Where(r => r.ReportedPlayerId == playerId)
            .ToArray();

        var distinctReporters = playerReports
            .Select(r => r.ReporterPlayerId)
            .Distinct()
            .Count();

        var trustedReportScore = playerReports
            .GroupBy(r => r.ReporterPlayerId)
            .Select(g => g.Max(r => Math.Clamp(r.ReporterTrustScore, 0, 2)))
            .Sum();

        var inbound = (transfers ?? Array.Empty<EconomyTransfer>())
            .Where(t => t.ToPlayerId == playerId)
            .ToArray();

        var freshInbound = inbound
            .Where(t => (t.FromAccountAgeHours ?? double.MaxValue) <= _options.FreshAccountHours)
            .ToArray();

        return new FeatureVector
        {
            PlayerId = playerId,
            TotalEvents = events.Length,
            MovementEvents = movementEvents.Length,
            RepeatedActionEvents = repeatedActionEvents,
            DurationSeconds = durationSeconds,
            ActionsPerMinute = events.Length / Math.Max(1, durationSeconds / 60.0),
            TimingCoefficientOfVariation = timingCv,
            TimingEntropy01 = timingEntropy,
            MovementEntropy01 = movementEntropy,
            RepeatedPathRatio01 = repeatedPathRatio,
            LongBreakRatio01 = longBreakRatio,
            FishingPerfectReactionRatio01 = perfectFishingRatio,
            FishingReactionSamples = fishingReactions.Count,
            DuplicateChatRatio01 = duplicateChatRatio,
            UniqueWorldCount = uniqueWorldCount,
            DistinctReporters = distinctReporters,
            TrustedReportScore = trustedReportScore,
            InboundTransfersFromFreshAccounts = freshInbound.Select(t => t.FromPlayerId).Distinct().Count(),
            InboundEstimatedValueFromFreshAccounts = freshInbound.Sum(t => t.EstimatedValue ?? Math.Max(1, t.Quantity)),
            AverageSourceSuspicionScore = freshInbound
                .Where(t => t.FromPreviousSuspicionScore.HasValue)
                .Select(t => t.FromPreviousSuspicionScore!.Value)
                .DefaultIfEmpty(0)
                .Average()
        };
    }

    private static bool IsRepeatedGameplayAction(GameAction action) => action is
        GameAction.BlockBreak or GameAction.BlockPlace or GameAction.Mine or
        GameAction.FarmHarvest or GameAction.FishCast or GameAction.FishHook or
        GameAction.AttackNpc or GameAction.PickUpItem;

    private static List<double> BuildActionDeltas(IReadOnlyList<PlayerEvent> events)
    {
        var repeated = events
            .Where(e => IsRepeatedGameplayAction(e.Action))
            .OrderBy(e => e.UnixMs)
            .ToArray();

        var deltas = new List<double>();
        for (var i = 1; i < repeated.Length; i++)
        {
            var delta = repeated[i].UnixMs - repeated[i - 1].UnixMs;
            if (delta is >= 50 and <= 30_000)
            {
                deltas.Add(delta);
            }
        }
        return deltas;
    }

    private static List<string> BuildMovementDirections(IReadOnlyList<PlayerEvent> moves)
    {
        var directions = new List<string>();
        for (var i = 1; i < moves.Count; i++)
        {
            var dx = Math.Sign(moves[i].X!.Value - moves[i - 1].X!.Value);
            var dy = Math.Sign(moves[i].Y!.Value - moves[i - 1].Y!.Value);
            directions.Add($"{dx},{dy}");
        }
        return directions;
    }

    private static double CalculateRepeatedPathRatio(IReadOnlyList<PlayerEvent> moves)
    {
        if (moves.Count < 12) return 0;
        var path = moves.Select(m => $"{m.X}:{m.Y}").ToArray();
        const int n = 6;
        if (path.Length < n * 2) return 0;

        var grams = new List<string>();
        for (var i = 0; i <= path.Length - n; i++)
        {
            grams.Add(string.Join(">", path.Skip(i).Take(n)));
        }

        var repeated = grams.GroupBy(g => g).Where(g => g.Count() > 1).Sum(g => g.Count() - 1);
        return Math.Clamp(repeated / (double)Math.Max(1, grams.Count), 0, 1);
    }

    private static double CalculateLongBreakRatio(IReadOnlyList<PlayerEvent> events, double durationSeconds)
    {
        if (events.Count < 2 || durationSeconds <= 0) return 0;
        var longBreakMs = 0L;
        for (var i = 1; i < events.Count; i++)
        {
            var delta = events[i].UnixMs - events[i - 1].UnixMs;
            if (delta >= 30_000)
            {
                longBreakMs += delta;
            }
        }
        return Math.Clamp(longBreakMs / (durationSeconds * 1000.0), 0, 1);
    }

    private static List<double> ExtractFishingReactionMs(IReadOnlyList<PlayerEvent> events)
    {
        var result = new List<double>();
        foreach (var e in events.Where(e => e.Action == GameAction.FishHook))
        {
            if (e.Meta is not null && e.Meta.TryGetValue("reactionMs", out var raw) && double.TryParse(raw, out var reactionMs))
            {
                result.Add(reactionMs);
            }
        }
        return result;
    }

    private static double CalculateDuplicateChatRatio(IReadOnlyList<PlayerEvent> events)
    {
        var messages = events
            .Where(e => e.Action == GameAction.ChatMessage && e.Meta is not null && e.Meta.TryGetValue("messageHash", out _))
            .Select(e => e.Meta!["messageHash"])
            .ToArray();

        if (messages.Length < 5) return 0;
        var duplicateCount = messages.Length - messages.Distinct().Count();
        return Math.Clamp(duplicateCount / (double)messages.Length, 0, 1);
    }
}
