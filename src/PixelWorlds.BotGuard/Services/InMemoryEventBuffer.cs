using PixelWorlds.BotGuard.Models;

namespace PixelWorlds.BotGuard.Services;

public sealed class InMemoryEventBuffer : IEventBuffer
{
    private readonly object _lock = new();
    private readonly List<PlayerEvent> _events = new();
    private readonly List<EconomyTransfer> _transfers = new();
    private readonly List<PlayerReport> _reports = new();

    public void AddEvent(PlayerEvent playerEvent)
    {
        lock (_lock) _events.Add(playerEvent);
    }

    public void AddTransfer(EconomyTransfer transfer)
    {
        lock (_lock) _transfers.Add(transfer);
    }

    public void AddReport(PlayerReport report)
    {
        lock (_lock) _reports.Add(report);
    }

    public AnalysisRequest BuildRequest(string playerId, TimeSpan window)
    {
        var now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        var min = now - (long)window.TotalMilliseconds;
        lock (_lock)
        {
            return new AnalysisRequest(
                playerId,
                _events.Where(e => e.PlayerId == playerId && e.UnixMs >= min).ToArray(),
                _transfers.Where(t => (t.ToPlayerId == playerId || t.FromPlayerId == playerId) && t.UnixMs >= min).ToArray(),
                _reports.Where(r => r.ReportedPlayerId == playerId && r.UnixMs >= min).ToArray(),
                now);
        }
    }
}
