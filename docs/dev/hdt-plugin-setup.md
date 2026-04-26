# HDT Plugin Setup

The plugin targets .NET Framework 4.7.2 because HDT plugin documentation currently requires that target.

## Build

Set `HDT_REFERENCE_PATH` to the installed `HearthstoneDeckTracker.exe`.

Example:

```powershell
$app = Get-ChildItem "$env:LOCALAPPDATA\HearthstoneDeckTracker" -Directory -Filter "app-*" | Sort-Object Name -Descending | Select-Object -First 1
$env:HDT_REFERENCE_PATH = Join-Path $app.FullName "HearthstoneDeckTracker.exe"
dotnet build src/BattlegroundHelper.Plugin/BattlegroundHelper.Plugin.csproj
```

## Install

Copy `BattlegroundHelper.Plugin.dll` and its required dependency files from the plugin build output into the HDT plugins folder. HDT can also load plugins from a zip archive.

Default HDT plugin folder:

```text
%AppData%\Hearthstone Deck Tracker\Plugins
```

Restart HDT, open `Options -> Tracker -> Plugins`, and enable `Battleground Helper`.

## Debug Snapshot

Click the plugin button `Capture Debug Snapshot` in HDT. The plugin writes a reflection dump to:

```text
%AppData%\BattlegroundHelper\hdt-debug-shape.txt
```

Use that dump to map HDT live objects into `GameSnapshot` fields in the next implementation pass.
