using PixelWorlds.BotGuard.Models;

namespace PixelWorlds.BotGuard.Services;

public interface IEventBuffer
{
    void AddEvent(PlayerEvent playerEvent);
    void AddTransfer(EconomyTransfer transfer);
    void AddReport(PlayerReport report);
    AnalysisRequest BuildRequest(string playerId, TimeSpan window);
}
