namespace PixelWorlds.BotGuard.Models;

public enum GameAction
{
    Unknown = 0,
    Login,
    Logout,
    WorldEnter,
    WorldExit,
    Move,
    Jump,
    BlockBreak,
    BlockPlace,
    Mine,
    FarmHarvest,
    FishCast,
    FishHook,
    AttackNpc,
    Craft,
    PickUpItem,
    DropItem,
    TradeStart,
    TradeComplete,
    ChatMessage,
    FriendRequest
}
