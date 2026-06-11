# PixelWorlds.BotGuard by EmreLutfi.com

Explainable **server-side bot detection** proof-of-concept for Pixel Worlds-style sandbox MMO event streams.

The goal is not to auto-ban players from a single suspicious action. The engine combines multiple independent signals into a transparent risk score and returns evidence that moderators can review.

## Why this project

Pixel Worlds is a social sandbox MMO with farming, mining, fishing, trading, chat, worlds, and a player-driven economy. Botting in this type of game is usually not one isolated action; it is a pattern across timing, movement, session behavior, reactions, and economy transfers.

This project turns those patterns into an explainable `Bot Suspicion Score`.

## What it detects

- **Timing consistency**: repeated gameplay actions with unusually stable delays.
- **Movement loops**: repeated path fragments and low movement entropy.
- **Fishing reaction precision**: reaction samples concentrated in an unnaturally narrow low-latency band.
- **Long sessions without human breaks**: high-throughput repeated actions over long windows.
- **Economy funneling**: fresh or suspicious accounts sending resources to a target account.
- **Duplicate chat spam**: repeated message hashes.
- **Trusted reports**: reports are used only to prioritize review, never to prove botting alone.

## Architecture

```txt
Game server / telemetry stream
        |
        v
PixelWorlds.BotGuard.Api
        |
        v
FeatureExtractor -> Rules -> BotScoringEngine
        |
        v
DetectionResult(score, level, recommendation, evidence)
```

## Recommended integration

1. Log authoritative server-side events: movement, mining, farming, fishing, trades, drops, chat hashes, session start/end.
2. Send events to BotGuard or run the core library inside the existing backend.
3. Use `DetectionResult.Level`:
   - `Normal`: no action.
   - `Monitor`: continue silent monitoring.
   - `ModeratorReview`: add to moderation queue with evidence.
   - `SoftRestriction`: temporarily limit high-risk actions and require human review.
4. Do not permanently ban from this score alone. Treat it as a decision-support system.

## Quick start

```bash
cd examples/PixelWorlds.BotGuard.Api
dotnet run
```

Open Swagger:

```txt
http://localhost:5000/swagger
```

Analyze a batch directly:

```bash
curl -X POST http://localhost:5000/analyze   -H "Content-Type: application/json"   --data-binary @../../samples/analyze.sample.json
```

## API endpoints

- `POST /events` stores a player event.
- `POST /transfers` stores an economy transfer.
- `POST /reports` stores a player report.
- `POST /analyze` analyzes a supplied event batch immediately.
- `GET /players/{playerId}/analysis?hours=4` analyzes buffered events.

## Event example

```json
{
  "playerId": "player_123",
  "sessionId": "session_abc",
  "worldId": "BOTFINDER",
  "action": "Mine",
  "unixMs": 1781180000000,
  "x": 42,
  "y": 16
}
```

## Output example

```json
{
  "playerId": "player_123",
  "score": 67,
  "level": "ModeratorReview",
  "recommendation": "Send to moderator review queue with rule evidence and recent event samples.",
  "ruleResults": [
    {
      "ruleName": "action_timing_consistency",
      "points": 20,
      "reason": "Repeated gameplay actions have unusually consistent timing. Review together with other signals, not alone."
    }
  ]
}
```

## Important notes

- This is a defensive anti-bot prototype, not a bot client.
- It does not read memory, bypass anti-cheat, automate gameplay, or reverse engineer Pixel Worlds.
- Thresholds in this repo are intentionally conservative placeholders. A real deployment should calibrate them with production data and false-positive review.
- The production system should keep exact thresholds private.

## Suggested next improvements

- Replace in-memory buffer with Redis/Kafka/PostgreSQL.
- Add moderator dashboard with evidence timeline.
- Train anomaly thresholds on labeled live data.
- Add graph analysis for economy/item transfers.
- Add device/account reputation features with privacy review.
