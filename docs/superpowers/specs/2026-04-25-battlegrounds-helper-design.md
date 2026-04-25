# Hearthstone Battlegrounds Helper Design

Date: 2026-04-25
Status: Approved design draft

## Goal

Build a Hearthstone Battlegrounds helper for Windows that starts as a Hearthstone Deck Tracker (HDT) plugin. The first version focuses on overlay and statistics, with in-game decision advice for economy and tempo. The system must remain open to later AI advice, richer meta data, opponent board history, and combat simulation.

The helper must stay read-only from the game's perspective. It may read HDT game state and Hearthstone logs through supported community tooling, but it must not automate gameplay, click for the player, inject into Hearthstone, scan memory, sniff packets, or modify game files.

## Current Game Context

As of 2026-04-25, the current Battlegrounds season is Season 13: Cataclysm Calls, introduced with Patch 35.2 on 2026-04-14.

Important Season 13 mechanics for the helper:

- Trinkets returned with an enhanced offering system.
- Anomalies and the Timewarped Tavern were removed from the Tavern.
- Demons gained the Fodder keyword.
- Dragons gained the Chromadrake keyword.
- The minion pool changed with new and returning minions.
- New heroes include Genn, Worgen King and Mister Clocksworth.

The helper must treat patch data as versioned. Advice, hero tiers, comp guidance, and card pools must be tied to a Hearthstone build or patch date.

## Product Scope

### MVP

The MVP includes:

- Hero Pick Assistant.
- Economy and Tempo Advisor.
- Personal Stats.
- Limited Meta Guidance.
- Local-first storage.
- A simple backend API for advice and meta data.
- Offline fallback using local rules and cached meta data.

### Deferred

The following are explicitly deferred:

- Opponent board history.
- Combat simulation.
- Deep comp planner.
- AI-generated advice.
- Account-level cloud sync.
- Duos-specific advice.
- Any automated game action.

## Architecture

The system has two main parts.

### HDT Plugin Client

The HDT plugin is responsible for:

- Listening to HDT game-state and log-derived events.
- Building normalized game snapshots.
- Rendering the in-game overlay.
- Persisting local match and turn statistics.
- Calling the backend when available.
- Falling back to local rules and cached meta data when offline.

The plugin does not call OpenAI or any model provider directly. Provider keys and model configuration stay outside the client.

### Advice Backend

The backend is responsible for:

- Running the server-side advice pipeline.
- Serving patch-aware meta data.
- Normalizing public or permitted data sources.
- Optionally receiving anonymized telemetry after user consent.
- Hosting the future AI provider adapter.

The backend can initially run as a local service or a lightweight hosted API. The API contract should stay stable so the deployment model can change later.

## Backend Layers

### Rules Engine

The rules engine produces deterministic advice. MVP rules cover:

- Hero pick ranking.
- Common tavern-up curves.
- Buy, roll, level, freeze, and hold suggestions.
- Simple triple detection.
- Shop value signals.
- Basic stabilization versus greed decisions.

Rules must explain their reasoning in short, player-facing language.

### Meta Provider

The meta provider supplies patch-aware reference data:

- Hero tiers.
- Hero plan notes.
- Comp summaries.
- Card pool and tribe availability.
- Tavern spell and trinket reference data.

Allowed source types:

- Local JSON maintained by the project.
- HearthstoneJSON and HearthSim data.
- Public pages or APIs where use is allowed.
- User-authorized integrations when available.

The product must not bypass paywalls, scrape private premium data, or copy paid Tier7/HSReplay data without permission.

### AI Provider

The AI provider is a later phase. It must be behind an adapter that is compatible with OpenAI-style APIs:

- `base_url`
- `api_key`
- `model`
- `messages`
- structured output
- optional tool/function calling

The AI receives normalized snapshots, not raw logs by default. The provider returns structured advice that the backend validates before sending it to the plugin.

## Game Snapshot Contract

The plugin sends snapshots at important phases:

- `hero_select`
- `recruit`
- `combat_start`
- `post_game`

Snapshot fields include:

- phase
- match id
- build or patch id
- mode
- turn
- gold
- health
- armor
- tavern tier
- hero
- offered heroes
- board
- hand
- shop
- tavern spells
- trinkets
- freeze state
- triple candidates
- active tribes
- local personal stats summary

The snapshot should be compact and schema-versioned.

## Advice Response Contract

The backend returns structured advice:

```json
{
  "schemaVersion": 1,
  "recommendation": {
    "action": "level",
    "confidence": 0.74,
    "title": "Level to Tavern 4",
    "reason": "Your board is stable enough and the weak shop makes leveling better than rolling.",
    "alternatives": [
      {
        "action": "buy",
        "reason": "Buying is safer this turn but has lower long-term upside."
      }
    ]
  },
  "meta": {
    "heroTier": "A",
    "suggestedDirections": ["Elemental", "Demon"]
  },
  "warnings": []
}
```

The plugin should tolerate missing fields and show a safe fallback message if the response cannot be parsed.

## Overlay Experience

### Hero Select Overlay

Shows each offered hero with:

- tier or rank signal
- short plan
- risk profile
- local player history for that hero
- suggested pick

### Recruit Phase Overlay

Shows:

- one primary action
- confidence
- short reason
- one or two alternatives
- relevant warning, such as "triple candidate in shop" or "weak board, avoid greedy level"

The overlay should be compact and avoid blocking core Hearthstone UI.

### Post-Game Summary

Shows:

- placement
- selected hero
- active comp direction if inferred
- key turn decisions
- updated personal stats

## Local Storage

The default data model is local-first.

Local tables or collections:

- `matches`: match id, date, mode, hero, placement, rating delta if available, active tribes, patch/build.
- `turns`: turn, gold, tavern tier, board summary, shop summary, advice action, observed player action.
- `hero_stats`: match count, average placement, top-4 rate, top-1 rate.
- `economy_stats`: tavern-up timing, stabilization patterns, advice follow rate.
- `meta_cache`: patch-aware hero tiers, comp notes, card pool, source timestamp.

## Privacy

By default:

- Match data stays local.
- Backend requests contain only the snapshot needed for advice.
- BattleTag, account id, replay id, and other direct identifiers are not sent.
- Raw logs are not sent.

Optional telemetry requires explicit user consent. Telemetry is anonymized and limited to match summaries and advice outcomes.

AI integration follows the same minimization rule. The AI receives a normalized snapshot and short history summary, not full raw logs unless the user opts in for debugging.

## Testing Strategy

### Log Fixture Tests

Use anonymized Hearthstone/HDT log fixtures to verify:

- hero select parsing
- recruit phase state
- tavern upgrades
- shop state
- triple candidates
- post-game placement

### Advice Engine Tests

Use snapshot fixtures to verify deterministic rules:

- 7 gold stable board and weak shop suggests level.
- weak board suggests buy or stabilize.
- triple candidate in shop suggests freeze when appropriate.
- hero pick assistant ranks offered heroes consistently.

### Overlay Smoke Tests

Manual HDT tests verify:

- plugin loads
- overlay appears in the correct phase
- backend unavailable fallback works
- stats update after a match

## Phases

### Phase 0: Technical Discovery

- Create HDT plugin skeleton.
- Confirm HDT APIs and Battlegrounds event access.
- Capture or create anonymized log fixtures.
- Validate local storage choice.

### Phase 1: MVP

- Hero Pick Assistant.
- Economy and Tempo Advisor.
- Personal Stats.
- Local meta cache.
- Simple backend advice API.
- Offline fallback.

### Phase 2: Meta Expansion

- Better comp guidance.
- Patch update pipeline.
- More detailed stats dashboard.
- Optional backend telemetry.

### Phase 3: AI Advice

- OpenAI-compatible provider adapter.
- Structured prompt and output.
- Backend validation of AI advice.
- User controls for AI enablement and data sharing.

### Phase 4: Combat and Opponent Features

- Opponent board history.
- Combat simulation if technically reliable.
- Duos-specific logic if needed.

## Acceptance Criteria

- The plugin loads in HDT.
- The helper does not modify Hearthstone or automate gameplay.
- Hero select overlay displays a suggested pick and reasoning.
- Recruit phase overlay can recommend `level`, `buy`, `roll`, `freeze`, and `hold`.
- Post-game stats update locally.
- Backend outage does not break the plugin.
- All advice is schema-versioned and can be tested with fixture snapshots.

## Research Sources

- Blizzard Season 13 announcement: https://hearthstone.blizzard.com/en-us/news/24244885/announcing-battlegrounds-season-13-cataclysm-calls
- Blizzard 35.2 patch notes: https://hearthstone.blizzard.com/blog/24271853
- Hearthstone Deck Tracker: https://github.com/HearthSim/Hearthstone-Deck-Tracker
- HDT log.config setup: https://github.com/HearthSim/Hearthstone-Deck-Tracker/wiki/Setting-up-the-log.config
- HearthstoneJSON: https://hearthstonejson.com/
- HearthSim card data docs: https://hearthsim.info/docs/cards/
- python-hslog: https://github.com/HearthSim/python-hslog
- Amalgadon Developer API: https://www.amalgadon.com/developers
- Blizzard Code of Conduct: https://us.support.blizzard.com/en/article/7390
- Blizzard EULA: https://www.blizzard.com/legal/08b946df-660a-40e4-a072-1fbde65173b1/blizzard-end-user-license-agreement
