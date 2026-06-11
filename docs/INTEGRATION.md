# Integration Guide

## Server-side events to log

Recommended fields:

- `playerId`
- `sessionId`
- `worldId`
- `action`
- `unixMs`
- optional coordinates: `x`, `y`
- optional `targetId`
- optional `meta`

Recommended actions:

- `Login`, `Logout`, `WorldEnter`, `WorldExit`
- `Move`, `Jump`
- `Mine`, `BlockBreak`, `BlockPlace`, `FarmHarvest`
- `FishCast`, `FishHook`
- `PickUpItem`, `DropItem`
- `TradeStart`, `TradeComplete`
- `ChatMessage`, `FriendRequest`

## Production storage

The sample API uses an in-memory buffer for simplicity. Production should use a durable stream/storage layer:

- Kafka or RabbitMQ for event streams
- Redis for short analysis windows
- PostgreSQL/ClickHouse/BigQuery for historical analytics
- Graph database or periodic graph jobs for economy funnel detection

## Privacy and safety

- Prefer message hashes over raw chat text for spam repetition detection.
- Avoid storing unnecessary private data.
- Keep thresholds private in production.
- Do not expose detailed thresholds to players.
- Use this score for review and friction, not blind permanent bans.
