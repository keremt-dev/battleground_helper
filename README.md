# Battleground Helper

Battleground Helper is an MVP foundation for a Windows helper app for Blizzard Hearthstone Battlegrounds. The project is designed to start as a Hearthstone Deck Tracker (HDT) plugin that shows overlay advice and local statistics without modifying Hearthstone or automating gameplay.

## Purpose

The first version focuses on:

- Hero pick guidance.
- Economy and tempo advice during recruit turns.
- Local personal statistics.
- Patch-aware static meta data.
- A backend API that can later host richer advice and OpenAI-compatible AI providers.
- An HDT plugin shell with a compact WPF overlay.

The project intentionally avoids unsafe behavior. It does not click, automate turns, read Hearthstone process memory, inject code into the game, sniff network traffic, or modify game files.

## Current Status

Implemented MVP foundation:

- Shared Core library with game snapshot and advice contracts.
- Static Season 13 / Patch 35.2 meta provider.
- Rule-based advice engine.
- Local JSON stats store.
- ASP.NET Core advice backend.
- HDT plugin client/fallback advice clients.
- HDT plugin shell and debug snapshot writer.
- WPF overlay window.
- Verification documentation.

Not implemented yet:

- Live HDT Battlegrounds object mapping into `GameSnapshot`.
- AI-generated advice.
- Opponent board history.
- Combat simulation.
- Duos-specific logic.

## Repository Layout

```text
src/
  BattlegroundHelper.Core/      Shared contracts, meta, rules, stats
  BattlegroundHelper.Api/       ASP.NET Core advice backend
  BattlegroundHelper.Plugin/    HDT plugin and WPF overlay
tests/
  BattlegroundHelper.Core.Tests/
  BattlegroundHelper.Api.Tests/
data/
  meta/35.2/meta.json           Static meta seed
docs/
  dev/                          Build and verification notes
  superpowers/                  Design spec and implementation plan
```

## Prerequisites

- Windows.
- .NET SDK `8.0.319` or compatible .NET 8 SDK.
- Hearthstone Deck Tracker for plugin build and manual smoke testing.
- Hearthstone installed for real in-game testing.

The repo includes `global.json` to select the .NET 8 SDK.

## Build And Test

From the repository root:

```powershell
dotnet test tests/BattlegroundHelper.Core.Tests/BattlegroundHelper.Core.Tests.csproj
dotnet test tests/BattlegroundHelper.Api.Tests/BattlegroundHelper.Api.Tests.csproj
dotnet build src/BattlegroundHelper.Api/BattlegroundHelper.Api.csproj
```

Expected result:

- Core tests pass.
- API tests pass.
- API builds with zero errors.

## Run The Backend

```powershell
dotnet run --project src/BattlegroundHelper.Api/BattlegroundHelper.Api.csproj
```

Available endpoints:

- `GET /health`
- `GET /v1/meta/current`
- `POST /v1/advice`

Example advice payload:

```json
{
  "schemaVersion": 1,
  "snapshot": {
    "schemaVersion": 1,
    "phase": 1,
    "offeredHeroes": [
      { "name": "Genn, Worgen King" },
      { "name": "Mister Clocksworth" }
    ]
  }
}
```

## Build The HDT Plugin

The plugin targets .NET Framework 4.7.2 and needs a local HDT executable reference.

Set `HDT_REFERENCE_PATH`:

```powershell
$app = Get-ChildItem "$env:LOCALAPPDATA\HearthstoneDeckTracker" -Directory -Filter "app-*" |
  Sort-Object Name -Descending |
  Select-Object -First 1

$env:HDT_REFERENCE_PATH = Join-Path $app.FullName "HearthstoneDeckTracker.exe"
dotnet build src/BattlegroundHelper.Plugin/BattlegroundHelper.Plugin.csproj
```

If HDT is not installed, plugin build fails with missing `Hearthstone_Deck_Tracker` references. Core and API builds do not require HDT.

## Install The Plugin In HDT

After building the plugin, copy the plugin output files into the HDT plugins folder:

```text
%AppData%\Hearthstone Deck Tracker\Plugins
```

Then:

1. Restart Hearthstone Deck Tracker.
2. Open `Options -> Tracker -> Plugins`.
3. Enable `Battleground Helper`.
4. Click `Capture Debug Snapshot` to write:

```text
%AppData%\BattlegroundHelper\hdt-debug-shape.txt
```

The debug snapshot is used to map live HDT objects into the shared `GameSnapshot` contract in the next implementation pass.

## Verification

See:

```text
docs/dev/mvp-verification.md
```

Current verified checks:

- Core tests: 20 passing.
- API tests: 3 passing.
- API build: passing.

Plugin build requires local HDT installation and `HDT_REFERENCE_PATH`.

## Development Notes

Design and plan documents:

- `docs/superpowers/specs/2026-04-25-battlegrounds-helper-design.md`
- `docs/superpowers/plans/2026-04-25-battlegrounds-helper-mvp.md`

The next useful development step is mapping HDT live Battlegrounds state into `GameSnapshot`, replacing the smoke snapshot currently used by the plugin shell.
