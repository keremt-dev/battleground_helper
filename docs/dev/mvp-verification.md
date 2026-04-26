# MVP Verification

## Automated Checks

Run:

```powershell
dotnet test tests/BattlegroundHelper.Core.Tests/BattlegroundHelper.Core.Tests.csproj
dotnet test tests/BattlegroundHelper.Api.Tests/BattlegroundHelper.Api.Tests.csproj
dotnet build src/BattlegroundHelper.Api/BattlegroundHelper.Api.csproj
```

Expected:

- Core tests pass.
- API tests pass.
- API builds.

## Plugin Build

Run:

```powershell
$app = Get-ChildItem "$env:LOCALAPPDATA\HearthstoneDeckTracker" -Directory -Filter "app-*" | Sort-Object Name -Descending | Select-Object -First 1
$env:HDT_REFERENCE_PATH = Join-Path $app.FullName "HearthstoneDeckTracker.exe"
dotnet build src/BattlegroundHelper.Plugin/BattlegroundHelper.Plugin.csproj
```

Expected:

- Plugin builds when HDT is installed.
- Missing HDT install is an environment issue, not a core/API failure.

## Manual HDT Smoke

1. Copy the plugin output into the HDT plugins folder.
2. Restart HDT.
3. Enable `Battleground Helper` in `Options -> Tracker -> Plugins`.
4. Click `Capture Debug Snapshot`.
5. Confirm `%AppData%\BattlegroundHelper\hdt-debug-shape.txt` exists.
6. Start a Battlegrounds game.
7. Confirm the overlay window appears and shows a fallback advice message.

## Safety Check

The MVP must not:

- click or send input to Hearthstone
- read process memory
- inject into Hearthstone
- sniff network packets
- modify Hearthstone files
