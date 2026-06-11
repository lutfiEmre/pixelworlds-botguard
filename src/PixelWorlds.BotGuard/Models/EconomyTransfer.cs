namespace PixelWorlds.BotGuard.Models;

public sealed record EconomyTransfer(
    string FromPlayerId,
    string ToPlayerId,
    string ItemId,
    long Quantity,
    long UnixMs,
    double? EstimatedValue = null,
    double? FromAccountAgeHours = null,
    double? FromPreviousSuspicionScore = null,
    string? TransferType = null
);
