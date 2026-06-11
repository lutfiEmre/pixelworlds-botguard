# Algorithm Design

## Core idea

BotGuard computes an explainable score from independent evidence groups. It avoids single-signal punishment because legitimate players can also grind for long sessions, repeat simple paths, or receive reports.

Final score:

```txt
score = clamp(sum(rule_points), 0, 100)
```

Risk levels:

```txt
0-29    Normal
30-59   Monitor
60-79   ModeratorReview
80-100  SoftRestriction + ModeratorReview
```

## Feature groups

### 1. Timing consistency

For repeated gameplay actions such as mining, farming, fishing, attacking, and pickup events, the engine computes action-to-action deltas. It then calculates:

- coefficient of variation: `std(delta) / mean(delta)`
- normalized entropy of rounded timing buckets
- actions per minute

Very low variation over many samples is suspicious only when combined with other rules.

### 2. Movement entropy and path loops

For movement events, the engine computes:

- directional entropy from step deltas
- repeated n-gram path ratio from coordinate sequences

Bots often repeat the same local route or patrol pattern. Real players usually have more variation.

### 3. Fishing reaction precision

If the game server can log fishing reaction time, BotGuard measures whether successful reactions are concentrated in a narrow low-latency range. This is useful because macro-like systems often react with consistent timing.

### 4. Session endurance

The engine checks long gameplay windows with high repeated action counts and almost no natural pauses. Long playtime alone is not suspicious; long playtime with high-throughput, low-variance behavior is.

### 5. Economy funneling

Bot accounts often send resources to a main account. The engine checks inbound transfers from fresh accounts and, if available, the previous suspicion score of the source accounts.

### 6. Reports

Reports increase review priority only when they come from distinct reporters with non-zero trust scores. Reports are not proof.

## Moderation philosophy

The safest workflow is:

1. Detect suspicious behavior.
2. Preserve evidence.
3. Apply temporary friction for high-risk cases.
4. Let moderators decide permanent action.

This reduces false bans and makes enforcement explainable.
