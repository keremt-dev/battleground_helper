# Battlegrounds Helper MVP Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Build the first vertical slice of the Battlegrounds helper: shared advice contracts, deterministic advice rules, local stats, a backend API, and an HDT plugin shell with overlay and offline fallback.

**Architecture:** Use a small monorepo with a `netstandard2.0` core library shared by the HDT plugin and backend. The HDT plugin targets `.NET Framework 4.7.2` because current HDT plugin docs require that target; the backend is an ASP.NET Core minimal API. AI advice is not implemented in this plan, but the backend contract keeps provider keys out of the plugin and leaves room for an OpenAI-compatible adapter.

**Tech Stack:** C#, .NET SDK, .NET Framework 4.7.2 HDT plugin, WPF overlay, ASP.NET Core minimal API, xUnit, `System.Text.Json`.

---

## Scope

This plan implements Phase 0 and the Phase 1 MVP foundation from the approved spec:

- Hero Pick Assistant foundation.
- Economy and Tempo Advisor foundation.
- Personal Stats local storage.
- Limited static meta cache.
- Backend advice API.
- HDT plugin skeleton, backend client, overlay shell, and debug snapshot capture.

This plan does not implement:

- AI-generated advice.
- Opponent board history.
- Combat simulation.
- Duos-specific logic.
- Automated gameplay actions.

## File Structure

- `BattlegroundHelper.sln`: solution file.
- `src/BattlegroundHelper.Core/`: shared models, rules, meta provider, stats store.
- `src/BattlegroundHelper.Api/`: ASP.NET Core backend.
- `src/BattlegroundHelper.Plugin/`: HDT plugin and WPF overlay.
- `tests/BattlegroundHelper.Core.Tests/`: core unit tests.
- `tests/BattlegroundHelper.Api.Tests/`: backend endpoint tests.
- `data/meta/35.2/meta.json`: initial Season 13 meta seed.
- `docs/dev/hdt-plugin-setup.md`: local HDT reference and plugin install notes.

## External References To Check Before Implementation

- HDT plugin creation currently targets `.NET Framework 4.7.2`: https://github.com/HearthSim/Hearthstone-Deck-Tracker/wiki/Creating-Plugins
- HDT basic plugin tutorial documents `IPlugin`, `GameEvents`, and `OnUpdate()`: https://github.com/HearthSim/Hearthstone-Deck-Tracker/wiki/Basic-plugin-creation-tutorial
- HDT plugin install path and manual install flow: https://github.com/HearthSim/Hearthstone-Deck-Tracker/wiki/Available-Plugins

---

### Task 1: Scaffold Solution And Projects

**Files:**
- Create: `BattlegroundHelper.sln`
- Create: `src/BattlegroundHelper.Core/BattlegroundHelper.Core.csproj`
- Create: `src/BattlegroundHelper.Api/BattlegroundHelper.Api.csproj`
- Create: `src/BattlegroundHelper.Plugin/BattlegroundHelper.Plugin.csproj`
- Create: `tests/BattlegroundHelper.Core.Tests/BattlegroundHelper.Core.Tests.csproj`
- Create: `tests/BattlegroundHelper.Api.Tests/BattlegroundHelper.Api.Tests.csproj`
- Create: `Directory.Build.props`
- Create: `.gitignore`

- [ ] **Step 1: Create the solution and projects**

Run:

```powershell
dotnet new sln -n BattlegroundHelper
dotnet new classlib -n BattlegroundHelper.Core -o src/BattlegroundHelper.Core -f netstandard2.0
dotnet new web -n BattlegroundHelper.Api -o src/BattlegroundHelper.Api -f net8.0
dotnet new classlib -n BattlegroundHelper.Plugin -o src/BattlegroundHelper.Plugin -f net472
dotnet new xunit -n BattlegroundHelper.Core.Tests -o tests/BattlegroundHelper.Core.Tests -f net8.0
dotnet new xunit -n BattlegroundHelper.Api.Tests -o tests/BattlegroundHelper.Api.Tests -f net8.0
dotnet sln BattlegroundHelper.sln add src/BattlegroundHelper.Core/BattlegroundHelper.Core.csproj
dotnet sln BattlegroundHelper.sln add src/BattlegroundHelper.Api/BattlegroundHelper.Api.csproj
dotnet sln BattlegroundHelper.sln add src/BattlegroundHelper.Plugin/BattlegroundHelper.Plugin.csproj
dotnet sln BattlegroundHelper.sln add tests/BattlegroundHelper.Core.Tests/BattlegroundHelper.Core.Tests.csproj
dotnet sln BattlegroundHelper.sln add tests/BattlegroundHelper.Api.Tests/BattlegroundHelper.Api.Tests.csproj
dotnet add src/BattlegroundHelper.Api/BattlegroundHelper.Api.csproj reference src/BattlegroundHelper.Core/BattlegroundHelper.Core.csproj
dotnet add src/BattlegroundHelper.Plugin/BattlegroundHelper.Plugin.csproj reference src/BattlegroundHelper.Core/BattlegroundHelper.Core.csproj
dotnet add tests/BattlegroundHelper.Core.Tests/BattlegroundHelper.Core.Tests.csproj reference src/BattlegroundHelper.Core/BattlegroundHelper.Core.csproj
dotnet add tests/BattlegroundHelper.Api.Tests/BattlegroundHelper.Api.Tests.csproj reference src/BattlegroundHelper.Api/BattlegroundHelper.Api.csproj
dotnet add tests/BattlegroundHelper.Api.Tests/BattlegroundHelper.Api.Tests.csproj package Microsoft.AspNetCore.Mvc.Testing
```

Expected: all projects are added to `BattlegroundHelper.sln`.

- [ ] **Step 2: Replace `Directory.Build.props`**

Create `Directory.Build.props` with:

```xml
<Project>
  <PropertyGroup>
    <LangVersion>latest</LangVersion>
    <Nullable>enable</Nullable>
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
  </PropertyGroup>
</Project>
```

- [ ] **Step 3: Replace `.gitignore`**

Create `.gitignore` with:

```gitignore
bin/
obj/
.vs/
.vscode/
TestResults/
*.user
*.suo
*.nupkg
.superpowers/
src/BattlegroundHelper.Plugin/lib/
local.settings.json
```

- [ ] **Step 4: Replace the plugin project file**

Replace `src/BattlegroundHelper.Plugin/BattlegroundHelper.Plugin.csproj` with:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net472</TargetFramework>
    <OutputType>Library</OutputType>
    <UseWPF>true</UseWPF>
    <AssemblyName>BattlegroundHelper.Plugin</AssemblyName>
    <RootNamespace>BattlegroundHelper.Plugin</RootNamespace>
  </PropertyGroup>

  <ItemGroup>
    <ProjectReference Include="..\BattlegroundHelper.Core\BattlegroundHelper.Core.csproj" />
  </ItemGroup>

  <ItemGroup Condition="Exists('$(HDT_REFERENCE_PATH)')">
    <Reference Include="HearthstoneDeckTracker">
      <HintPath>$(HDT_REFERENCE_PATH)</HintPath>
      <Private>false</Private>
    </Reference>
  </ItemGroup>

  <ItemGroup>
    <Reference Include="PresentationCore" />
    <Reference Include="PresentationFramework" />
    <Reference Include="WindowsBase" />
    <Reference Include="System.Xaml" />
  </ItemGroup>
</Project>
```

- [ ] **Step 5: Run the first build**

Run:

```powershell
dotnet build BattlegroundHelper.sln
```

Expected: Core, API, and tests build. Plugin may fail until `HDT_REFERENCE_PATH` points to `HearthstoneDeckTracker.exe`; if only the plugin fails with a missing HDT reference, continue to Task 8 before validating plugin compilation.

- [ ] **Step 6: Commit scaffold**

Run:

```powershell
git add .
git commit -m "chore: scaffold Battlegrounds helper solution"
```

---

### Task 2: Add Core Snapshot And Advice Contracts

**Files:**
- Create: `src/BattlegroundHelper.Core/Contracts/GameContracts.cs`
- Create: `src/BattlegroundHelper.Core/Contracts/AdviceContracts.cs`
- Delete: `src/BattlegroundHelper.Core/Class1.cs`
- Test: `tests/BattlegroundHelper.Core.Tests/Contracts/AdviceContractTests.cs`

- [ ] **Step 1: Delete generated template class**

Run:

```powershell
Remove-Item -LiteralPath src/BattlegroundHelper.Core/Class1.cs
```

Expected: generated `Class1.cs` is removed.

- [ ] **Step 2: Add game snapshot contracts**

Create `src/BattlegroundHelper.Core/Contracts/GameContracts.cs` with:

```csharp
using System.Collections.Generic;

namespace BattlegroundHelper.Core.Contracts
{
    public enum GamePhase
    {
        Unknown = 0,
        HeroSelect = 1,
        Recruit = 2,
        CombatStart = 3,
        PostGame = 4
    }

    public sealed class GameSnapshot
    {
        public int SchemaVersion { get; set; } = 1;
        public string MatchId { get; set; } = "";
        public string Patch { get; set; } = "";
        public string Mode { get; set; } = "battlegrounds";
        public GamePhase Phase { get; set; } = GamePhase.Unknown;
        public int Turn { get; set; }
        public int Gold { get; set; }
        public int Health { get; set; }
        public int Armor { get; set; }
        public int TavernTier { get; set; }
        public int TavernUpgradeCost { get; set; }
        public string Hero { get; set; } = "";
        public bool IsFrozen { get; set; }
        public List<HeroOption> OfferedHeroes { get; set; } = new List<HeroOption>();
        public List<MinionState> Board { get; set; } = new List<MinionState>();
        public List<HandCard> Hand { get; set; } = new List<HandCard>();
        public List<ShopItem> Shop { get; set; } = new List<ShopItem>();
        public List<string> ActiveTribes { get; set; } = new List<string>();
        public List<string> TripleCandidates { get; set; } = new List<string>();
        public PersonalStatsSummary PersonalStats { get; set; } = new PersonalStatsSummary();
    }

    public sealed class HeroOption
    {
        public string Name { get; set; } = "";
        public string CardId { get; set; } = "";
    }

    public sealed class MinionState
    {
        public string Name { get; set; } = "";
        public string CardId { get; set; } = "";
        public int Attack { get; set; }
        public int Health { get; set; }
        public int TavernTier { get; set; }
        public bool IsGolden { get; set; }
        public bool HasTaunt { get; set; }
        public bool HasDivineShield { get; set; }
        public bool HasReborn { get; set; }
        public List<string> Tribes { get; set; } = new List<string>();
    }

    public sealed class HandCard
    {
        public string Name { get; set; } = "";
        public string CardId { get; set; } = "";
        public string CardType { get; set; } = "";
    }

    public sealed class ShopItem
    {
        public string Name { get; set; } = "";
        public string CardId { get; set; } = "";
        public string CardType { get; set; } = "minion";
        public int Cost { get; set; } = 3;
        public int TavernTier { get; set; }
        public int Attack { get; set; }
        public int Health { get; set; }
        public List<string> Tribes { get; set; } = new List<string>();
    }

    public sealed class PersonalStatsSummary
    {
        public int GamesWithHero { get; set; }
        public double AveragePlacementWithHero { get; set; }
        public double Top4RateWithHero { get; set; }
        public double Top1RateWithHero { get; set; }
    }
}
```

- [ ] **Step 3: Add advice contracts**

Create `src/BattlegroundHelper.Core/Contracts/AdviceContracts.cs` with:

```csharp
using System.Collections.Generic;

namespace BattlegroundHelper.Core.Contracts
{
    public enum AdviceAction
    {
        None = 0,
        PickHero = 1,
        Level = 2,
        Buy = 3,
        Roll = 4,
        Freeze = 5,
        Hold = 6,
        Stabilize = 7
    }

    public sealed class AdviceRequest
    {
        public int SchemaVersion { get; set; } = 1;
        public GameSnapshot Snapshot { get; set; } = new GameSnapshot();
    }

    public sealed class AdviceResponse
    {
        public int SchemaVersion { get; set; } = 1;
        public Recommendation Recommendation { get; set; } = new Recommendation();
        public AdviceMeta Meta { get; set; } = new AdviceMeta();
        public List<string> Warnings { get; set; } = new List<string>();
    }

    public sealed class Recommendation
    {
        public AdviceAction Action { get; set; } = AdviceAction.None;
        public double Confidence { get; set; }
        public string Title { get; set; } = "";
        public string Reason { get; set; } = "";
        public List<AlternativeRecommendation> Alternatives { get; set; } = new List<AlternativeRecommendation>();
    }

    public sealed class AlternativeRecommendation
    {
        public AdviceAction Action { get; set; } = AdviceAction.None;
        public string Reason { get; set; } = "";
    }

    public sealed class AdviceMeta
    {
        public string HeroTier { get; set; } = "";
        public List<string> SuggestedDirections { get; set; } = new List<string>();
    }
}
```

- [ ] **Step 4: Write serialization tests**

Create `tests/BattlegroundHelper.Core.Tests/Contracts/AdviceContractTests.cs` with:

```csharp
using System.Text.Json;
using BattlegroundHelper.Core.Contracts;
using Xunit;

namespace BattlegroundHelper.Core.Tests.Contracts
{
    public sealed class AdviceContractTests
    {
        [Fact]
        public void AdviceRequest_RoundTripsThroughJson()
        {
            var request = new AdviceRequest
            {
                Snapshot = new GameSnapshot
                {
                    MatchId = "match-1",
                    Patch = "35.2",
                    Phase = GamePhase.Recruit,
                    Turn = 4,
                    Gold = 7,
                    TavernTier = 2,
                    TavernUpgradeCost = 4,
                    Hero = "Millificent Manastorm"
                }
            };

            var json = JsonSerializer.Serialize(request);
            var actual = JsonSerializer.Deserialize<AdviceRequest>(json);

            Assert.NotNull(actual);
            Assert.Equal("match-1", actual!.Snapshot.MatchId);
            Assert.Equal(GamePhase.Recruit, actual.Snapshot.Phase);
            Assert.Equal(7, actual.Snapshot.Gold);
        }

        [Fact]
        public void AdviceResponse_DefaultsAreSafeForOverlay()
        {
            var response = new AdviceResponse();

            Assert.Equal(1, response.SchemaVersion);
            Assert.Equal(AdviceAction.None, response.Recommendation.Action);
            Assert.Empty(response.Warnings);
            Assert.Empty(response.Meta.SuggestedDirections);
        }
    }
}
```

- [ ] **Step 5: Run contract tests**

Run:

```powershell
dotnet test tests/BattlegroundHelper.Core.Tests/BattlegroundHelper.Core.Tests.csproj --filter AdviceContractTests
```

Expected: both tests pass.

- [ ] **Step 6: Commit contracts**

Run:

```powershell
git add src/BattlegroundHelper.Core tests/BattlegroundHelper.Core.Tests
git commit -m "feat: add advice snapshot contracts"
```

---

### Task 3: Add Static Meta Provider

**Files:**
- Create: `src/BattlegroundHelper.Core/Meta/HeroMeta.cs`
- Create: `src/BattlegroundHelper.Core/Meta/IMetaProvider.cs`
- Create: `src/BattlegroundHelper.Core/Meta/StaticMetaProvider.cs`
- Create: `data/meta/35.2/meta.json`
- Test: `tests/BattlegroundHelper.Core.Tests/Meta/StaticMetaProviderTests.cs`

- [ ] **Step 1: Add meta models and interface**

Create `src/BattlegroundHelper.Core/Meta/HeroMeta.cs` with:

```csharp
using System.Collections.Generic;

namespace BattlegroundHelper.Core.Meta
{
    public sealed class HeroMeta
    {
        public string Name { get; set; } = "";
        public string Tier { get; set; } = "C";
        public double AveragePlacement { get; set; } = 4.5;
        public double Top4Rate { get; set; } = 0.5;
        public List<string> Directions { get; set; } = new List<string>();
        public string Plan { get; set; } = "";
    }

    public sealed class MetaDocument
    {
        public int SchemaVersion { get; set; } = 1;
        public string Patch { get; set; } = "";
        public List<HeroMeta> Heroes { get; set; } = new List<HeroMeta>();
    }
}
```

Create `src/BattlegroundHelper.Core/Meta/IMetaProvider.cs` with:

```csharp
namespace BattlegroundHelper.Core.Meta
{
    public interface IMetaProvider
    {
        string Patch { get; }
        HeroMeta GetHero(string heroName);
    }
}
```

- [ ] **Step 2: Add static meta provider**

Create `src/BattlegroundHelper.Core/Meta/StaticMetaProvider.cs` with:

```csharp
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace BattlegroundHelper.Core.Meta
{
    public sealed class StaticMetaProvider : IMetaProvider
    {
        private readonly Dictionary<string, HeroMeta> _heroes;
        private readonly HeroMeta _defaultHero = new HeroMeta
        {
            Name = "Unknown",
            Tier = "C",
            AveragePlacement = 4.5,
            Top4Rate = 0.5,
            Plan = "Use standard tempo rules until more specific hero data is available."
        };

        public StaticMetaProvider(MetaDocument document)
        {
            if (document == null)
                throw new ArgumentNullException(nameof(document));

            Patch = document.Patch;
            _heroes = document.Heroes.ToDictionary(h => h.Name, StringComparer.OrdinalIgnoreCase);
        }

        public string Patch { get; }

        public HeroMeta GetHero(string heroName)
        {
            if (string.IsNullOrWhiteSpace(heroName))
                return _defaultHero;

            return _heroes.TryGetValue(heroName, out var hero) ? hero : _defaultHero;
        }

        public static StaticMetaProvider FromJson(string json)
        {
            var document = JsonSerializer.Deserialize<MetaDocument>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (document == null)
                throw new InvalidOperationException("Meta JSON could not be parsed.");

            return new StaticMetaProvider(document);
        }

        public static StaticMetaProvider FromFile(string path)
        {
            return FromJson(File.ReadAllText(path));
        }
    }
}
```

- [ ] **Step 3: Add initial meta seed**

Create `data/meta/35.2/meta.json` with:

```json
{
  "schemaVersion": 1,
  "patch": "35.2",
  "heroes": [
    {
      "name": "Genn, Worgen King",
      "tier": "S",
      "averagePlacement": 3.6,
      "top4Rate": 0.67,
      "directions": ["Flexible Tempo", "Hero Power Value"],
      "plan": "Prioritize stable economy and hero-power value because Genn has strong general tempo."
    },
    {
      "name": "Millificent Manastorm",
      "tier": "A",
      "averagePlacement": 3.8,
      "top4Rate": 0.65,
      "directions": ["Mech", "Tempo"],
      "plan": "Lean toward Mech shops and preserve tempo while looking for scaling pieces."
    },
    {
      "name": "Chenvaala",
      "tier": "A",
      "averagePlacement": 3.9,
      "top4Rate": 0.64,
      "directions": ["Elemental", "Economy"],
      "plan": "Favor Elemental shops and level aggressively when the hero power discounts upgrades."
    },
    {
      "name": "Mister Clocksworth",
      "tier": "B",
      "averagePlacement": 4.3,
      "top4Rate": 0.54,
      "directions": ["Upgrade Synergy", "Tempo"],
      "plan": "Look for boards that benefit from upgrade acceleration and avoid weak greedy turns."
    }
  ]
}
```

- [ ] **Step 4: Write meta provider tests**

Create `tests/BattlegroundHelper.Core.Tests/Meta/StaticMetaProviderTests.cs` with:

```csharp
using BattlegroundHelper.Core.Meta;
using Xunit;

namespace BattlegroundHelper.Core.Tests.Meta
{
    public sealed class StaticMetaProviderTests
    {
        [Fact]
        public void GetHero_ReturnsKnownHeroIgnoringCase()
        {
            var provider = StaticMetaProvider.FromJson(@"{
              ""patch"": ""35.2"",
              ""heroes"": [
                { ""name"": ""Chenvaala"", ""tier"": ""A"", ""averagePlacement"": 3.9, ""top4Rate"": 0.64, ""directions"": [""Elemental""], ""plan"": ""Elemental plan."" }
              ]
            }");

            var hero = provider.GetHero("chenvaala");

            Assert.Equal("Chenvaala", hero.Name);
            Assert.Equal("A", hero.Tier);
            Assert.Contains("Elemental", hero.Directions);
        }

        [Fact]
        public void GetHero_ReturnsSafeDefaultForUnknownHero()
        {
            var provider = StaticMetaProvider.FromJson(@"{ ""patch"": ""35.2"", ""heroes"": [] }");

            var hero = provider.GetHero("Not A Hero");

            Assert.Equal("Unknown", hero.Name);
            Assert.Equal("C", hero.Tier);
            Assert.True(hero.Top4Rate > 0);
        }
    }
}
```

- [ ] **Step 5: Run meta tests**

Run:

```powershell
dotnet test tests/BattlegroundHelper.Core.Tests/BattlegroundHelper.Core.Tests.csproj --filter StaticMetaProviderTests
```

Expected: both tests pass.

- [ ] **Step 6: Commit meta provider**

Run:

```powershell
git add src/BattlegroundHelper.Core tests/BattlegroundHelper.Core.Tests data/meta
git commit -m "feat: add static Battlegrounds meta provider"
```

---

### Task 4: Add Rule-Based Advice Engine

**Files:**
- Create: `src/BattlegroundHelper.Core/Advice/IAdviceEngine.cs`
- Create: `src/BattlegroundHelper.Core/Advice/RuleBasedAdviceEngine.cs`
- Test: `tests/BattlegroundHelper.Core.Tests/Advice/RuleBasedAdviceEngineTests.cs`

- [ ] **Step 1: Add advice engine interface**

Create `src/BattlegroundHelper.Core/Advice/IAdviceEngine.cs` with:

```csharp
using BattlegroundHelper.Core.Contracts;

namespace BattlegroundHelper.Core.Advice
{
    public interface IAdviceEngine
    {
        AdviceResponse GetAdvice(AdviceRequest request);
    }
}
```

- [ ] **Step 2: Add rule-based engine**

Create `src/BattlegroundHelper.Core/Advice/RuleBasedAdviceEngine.cs` with:

```csharp
using System;
using System.Linq;
using BattlegroundHelper.Core.Contracts;
using BattlegroundHelper.Core.Meta;

namespace BattlegroundHelper.Core.Advice
{
    public sealed class RuleBasedAdviceEngine : IAdviceEngine
    {
        private readonly IMetaProvider _metaProvider;

        public RuleBasedAdviceEngine(IMetaProvider metaProvider)
        {
            _metaProvider = metaProvider ?? throw new ArgumentNullException(nameof(metaProvider));
        }

        public AdviceResponse GetAdvice(AdviceRequest request)
        {
            var snapshot = request?.Snapshot ?? new GameSnapshot();

            if (snapshot.Phase == GamePhase.HeroSelect)
                return HeroPickAdvice(snapshot);

            if (snapshot.Phase == GamePhase.Recruit)
                return RecruitAdvice(snapshot);

            return new AdviceResponse
            {
                Recommendation = new Recommendation
                {
                    Action = AdviceAction.Hold,
                    Confidence = 0.4,
                    Title = "No active decision",
                    Reason = "The helper only gives MVP advice during hero select and recruit phases."
                }
            };
        }

        private AdviceResponse HeroPickAdvice(GameSnapshot snapshot)
        {
            var ranked = snapshot.OfferedHeroes
                .Select(h => _metaProvider.GetHero(h.Name))
                .OrderBy(h => h.AveragePlacement)
                .ThenByDescending(h => h.Top4Rate)
                .ToList();

            var best = ranked.FirstOrDefault() ?? _metaProvider.GetHero("");

            return new AdviceResponse
            {
                Recommendation = new Recommendation
                {
                    Action = AdviceAction.PickHero,
                    Confidence = best.Name == "Unknown" ? 0.45 : 0.72,
                    Title = best.Name == "Unknown" ? "Pick your strongest comfort hero" : $"Pick {best.Name}",
                    Reason = best.Plan
                },
                Meta = new AdviceMeta
                {
                    HeroTier = best.Tier,
                    SuggestedDirections = best.Directions
                }
            };
        }

        private AdviceResponse RecruitAdvice(GameSnapshot snapshot)
        {
            var heroMeta = _metaProvider.GetHero(snapshot.Hero);
            var boardPower = snapshot.Board.Sum(m => m.Attack + m.Health);
            var shopValue = snapshot.Shop.Sum(s => s.Attack + s.Health + s.TavernTier);

            if (snapshot.TripleCandidates.Count > 0 && snapshot.Gold < 6 && !snapshot.IsFrozen)
            {
                return Response(
                    AdviceAction.Freeze,
                    0.78,
                    "Freeze for the triple",
                    $"You have a triple candidate: {snapshot.TripleCandidates[0]}. Preserve the shop if you cannot buy it now.",
                    heroMeta);
            }

            if (snapshot.Turn == 1 && snapshot.Gold >= 3 && snapshot.Shop.Count > 0)
            {
                return Response(
                    AdviceAction.Buy,
                    0.82,
                    "Buy the best tempo minion",
                    "Turn 1 is usually about putting stats on board instead of rolling.",
                    heroMeta);
            }

            if (snapshot.Health <= 20 && boardPower < 18 && snapshot.Shop.Count > 0)
            {
                return Response(
                    AdviceAction.Stabilize,
                    0.74,
                    "Stabilize before leveling",
                    "Your health and board are low, so buying immediate stats is safer than taking a greedy level.",
                    heroMeta);
            }

            if (snapshot.TavernUpgradeCost > 0 &&
                snapshot.Gold >= snapshot.TavernUpgradeCost &&
                snapshot.TavernTier <= 4 &&
                boardPower >= 12 &&
                shopValue < 30)
            {
                return Response(
                    AdviceAction.Level,
                    0.73,
                    $"Level to Tavern {snapshot.TavernTier + 1}",
                    "Your board is stable enough and the current shop is not strong enough to delay the upgrade.",
                    heroMeta);
            }

            if (snapshot.Gold > 1 && snapshot.Shop.Count > 0 && shopValue < 18)
            {
                return Response(
                    AdviceAction.Roll,
                    0.62,
                    "Roll for a better shop",
                    "The visible shop has low immediate value and you have enough gold to look for stronger options.",
                    heroMeta);
            }

            if (snapshot.Shop.Count > 0)
            {
                return Response(
                    AdviceAction.Buy,
                    0.66,
                    "Buy for tempo",
                    "The current shop is acceptable and spending gold on stats is better than floating resources.",
                    heroMeta);
            }

            return Response(
                AdviceAction.Hold,
                0.5,
                "Hold position",
                "There is no clear shop action from the available snapshot.",
                heroMeta);
        }

        private static AdviceResponse Response(
            AdviceAction action,
            double confidence,
            string title,
            string reason,
            HeroMeta heroMeta)
        {
            return new AdviceResponse
            {
                Recommendation = new Recommendation
                {
                    Action = action,
                    Confidence = confidence,
                    Title = title,
                    Reason = reason,
                    Alternatives =
                    {
                        new AlternativeRecommendation
                        {
                            Action = AdviceAction.Buy,
                            Reason = "Buying is the safe fallback when the board is behind or the rule confidence is low."
                        }
                    }
                },
                Meta = new AdviceMeta
                {
                    HeroTier = heroMeta.Tier,
                    SuggestedDirections = heroMeta.Directions
                }
            };
        }
    }
}
```

- [ ] **Step 3: Write advice tests**

Create `tests/BattlegroundHelper.Core.Tests/Advice/RuleBasedAdviceEngineTests.cs` with:

```csharp
using BattlegroundHelper.Core.Advice;
using BattlegroundHelper.Core.Contracts;
using BattlegroundHelper.Core.Meta;
using Xunit;

namespace BattlegroundHelper.Core.Tests.Advice
{
    public sealed class RuleBasedAdviceEngineTests
    {
        private static RuleBasedAdviceEngine CreateEngine()
        {
            var meta = StaticMetaProvider.FromJson(@"{
              ""patch"": ""35.2"",
              ""heroes"": [
                { ""name"": ""Chenvaala"", ""tier"": ""A"", ""averagePlacement"": 3.9, ""top4Rate"": 0.64, ""directions"": [""Elemental""], ""plan"": ""Favor Elemental shops."" },
                { ""name"": ""Mister Clocksworth"", ""tier"": ""B"", ""averagePlacement"": 4.3, ""top4Rate"": 0.54, ""directions"": [""Tempo""], ""plan"": ""Use upgrade tempo."" }
              ]
            }");
            return new RuleBasedAdviceEngine(meta);
        }

        [Fact]
        public void HeroSelect_PicksBestOfferedHero()
        {
            var engine = CreateEngine();
            var request = new AdviceRequest
            {
                Snapshot = new GameSnapshot
                {
                    Phase = GamePhase.HeroSelect,
                    OfferedHeroes =
                    {
                        new HeroOption { Name = "Mister Clocksworth" },
                        new HeroOption { Name = "Chenvaala" }
                    }
                }
            };

            var response = engine.GetAdvice(request);

            Assert.Equal(AdviceAction.PickHero, response.Recommendation.Action);
            Assert.Contains("Chenvaala", response.Recommendation.Title);
            Assert.Equal("A", response.Meta.HeroTier);
        }

        [Fact]
        public void Recruit_StableBoardWeakShopSuggestsLevel()
        {
            var engine = CreateEngine();
            var request = new AdviceRequest
            {
                Snapshot = new GameSnapshot
                {
                    Phase = GamePhase.Recruit,
                    Hero = "Chenvaala",
                    Turn = 4,
                    Gold = 7,
                    TavernTier = 2,
                    TavernUpgradeCost = 4,
                    Board =
                    {
                        new MinionState { Name = "Tempo One", Attack = 4, Health = 5 },
                        new MinionState { Name = "Tempo Two", Attack = 3, Health = 4 }
                    },
                    Shop =
                    {
                        new ShopItem { Name = "Weak Shop", Attack = 1, Health = 1, TavernTier = 1 }
                    }
                }
            };

            var response = engine.GetAdvice(request);

            Assert.Equal(AdviceAction.Level, response.Recommendation.Action);
            Assert.Contains("Tavern 3", response.Recommendation.Title);
        }

        [Fact]
        public void Recruit_LowHealthWeakBoardSuggestsStabilize()
        {
            var engine = CreateEngine();
            var request = new AdviceRequest
            {
                Snapshot = new GameSnapshot
                {
                    Phase = GamePhase.Recruit,
                    Hero = "Mister Clocksworth",
                    Health = 15,
                    Gold = 7,
                    TavernTier = 3,
                    TavernUpgradeCost = 7,
                    Board =
                    {
                        new MinionState { Name = "Small Minion", Attack = 2, Health = 2 }
                    },
                    Shop =
                    {
                        new ShopItem { Name = "Useful Minion", Attack = 4, Health = 4, TavernTier = 3 }
                    }
                }
            };

            var response = engine.GetAdvice(request);

            Assert.Equal(AdviceAction.Stabilize, response.Recommendation.Action);
        }

        [Fact]
        public void Recruit_TripleCandidateSuggestsFreeze()
        {
            var engine = CreateEngine();
            var request = new AdviceRequest
            {
                Snapshot = new GameSnapshot
                {
                    Phase = GamePhase.Recruit,
                    Hero = "Chenvaala",
                    Gold = 3,
                    IsFrozen = false,
                    TripleCandidates = { "Sellemental" }
                }
            };

            var response = engine.GetAdvice(request);

            Assert.Equal(AdviceAction.Freeze, response.Recommendation.Action);
            Assert.Contains("Sellemental", response.Recommendation.Reason);
        }
    }
}
```

- [ ] **Step 4: Run advice tests**

Run:

```powershell
dotnet test tests/BattlegroundHelper.Core.Tests/BattlegroundHelper.Core.Tests.csproj --filter RuleBasedAdviceEngineTests
```

Expected: all advice tests pass.

- [ ] **Step 5: Commit rule engine**

Run:

```powershell
git add src/BattlegroundHelper.Core tests/BattlegroundHelper.Core.Tests
git commit -m "feat: add rule based advice engine"
```

---

### Task 5: Add Local JSON Stats Store

**Files:**
- Create: `src/BattlegroundHelper.Core/Stats/StatsModels.cs`
- Create: `src/BattlegroundHelper.Core/Stats/IStatsStore.cs`
- Create: `src/BattlegroundHelper.Core/Stats/JsonStatsStore.cs`
- Test: `tests/BattlegroundHelper.Core.Tests/Stats/JsonStatsStoreTests.cs`

- [ ] **Step 1: Add stats models and store interface**

Create `src/BattlegroundHelper.Core/Stats/StatsModels.cs` with:

```csharp
using System;
using System.Collections.Generic;
using BattlegroundHelper.Core.Contracts;

namespace BattlegroundHelper.Core.Stats
{
    public sealed class MatchRecord
    {
        public string MatchId { get; set; } = "";
        public DateTimeOffset StartedAt { get; set; } = DateTimeOffset.UtcNow;
        public string Mode { get; set; } = "battlegrounds";
        public string Patch { get; set; } = "";
        public string Hero { get; set; } = "";
        public int Placement { get; set; }
        public List<string> ActiveTribes { get; set; } = new List<string>();
    }

    public sealed class TurnRecord
    {
        public string MatchId { get; set; } = "";
        public int Turn { get; set; }
        public int Gold { get; set; }
        public int TavernTier { get; set; }
        public AdviceAction AdviceAction { get; set; }
        public string ObservedAction { get; set; } = "";
    }

    public sealed class HeroStats
    {
        public string Hero { get; set; } = "";
        public int Games { get; set; }
        public double AveragePlacement { get; set; }
        public double Top4Rate { get; set; }
        public double Top1Rate { get; set; }
    }

    public sealed class StatsDocument
    {
        public int SchemaVersion { get; set; } = 1;
        public List<MatchRecord> Matches { get; set; } = new List<MatchRecord>();
        public List<TurnRecord> Turns { get; set; } = new List<TurnRecord>();
    }
}
```

Create `src/BattlegroundHelper.Core/Stats/IStatsStore.cs` with:

```csharp
using System.Collections.Generic;

namespace BattlegroundHelper.Core.Stats
{
    public interface IStatsStore
    {
        void AddMatch(MatchRecord match);
        void AddTurn(TurnRecord turn);
        IReadOnlyList<MatchRecord> GetRecentMatches(int count);
        HeroStats GetHeroStats(string hero);
    }
}
```

- [ ] **Step 2: Add JSON stats store**

Create `src/BattlegroundHelper.Core/Stats/JsonStatsStore.cs` with:

```csharp
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace BattlegroundHelper.Core.Stats
{
    public sealed class JsonStatsStore : IStatsStore
    {
        private readonly string _path;
        private readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        public JsonStatsStore(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("Stats path must not be empty.", nameof(path));

            _path = path;
            var directory = Path.GetDirectoryName(_path);
            if (!string.IsNullOrWhiteSpace(directory))
                Directory.CreateDirectory(directory);

            if (!File.Exists(_path))
                Save(new StatsDocument());
        }

        public void AddMatch(MatchRecord match)
        {
            var document = Load();
            document.Matches.RemoveAll(m => m.MatchId == match.MatchId);
            document.Matches.Add(match);
            Save(document);
        }

        public void AddTurn(TurnRecord turn)
        {
            var document = Load();
            document.Turns.Add(turn);
            Save(document);
        }

        public IReadOnlyList<MatchRecord> GetRecentMatches(int count)
        {
            return Load().Matches
                .OrderByDescending(m => m.StartedAt)
                .Take(count)
                .ToList();
        }

        public HeroStats GetHeroStats(string hero)
        {
            var matches = Load().Matches
                .Where(m => string.Equals(m.Hero, hero, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (matches.Count == 0)
                return new HeroStats { Hero = hero };

            return new HeroStats
            {
                Hero = hero,
                Games = matches.Count,
                AveragePlacement = matches.Average(m => m.Placement),
                Top4Rate = matches.Count(m => m.Placement >= 1 && m.Placement <= 4) / (double)matches.Count,
                Top1Rate = matches.Count(m => m.Placement == 1) / (double)matches.Count
            };
        }

        private StatsDocument Load()
        {
            var json = File.ReadAllText(_path);
            return JsonSerializer.Deserialize<StatsDocument>(json, _jsonOptions) ?? new StatsDocument();
        }

        private void Save(StatsDocument document)
        {
            File.WriteAllText(_path, JsonSerializer.Serialize(document, _jsonOptions));
        }
    }
}
```

- [ ] **Step 3: Write stats store tests**

Create `tests/BattlegroundHelper.Core.Tests/Stats/JsonStatsStoreTests.cs` with:

```csharp
using System;
using System.IO;
using BattlegroundHelper.Core.Contracts;
using BattlegroundHelper.Core.Stats;
using Xunit;

namespace BattlegroundHelper.Core.Tests.Stats
{
    public sealed class JsonStatsStoreTests
    {
        [Fact]
        public void AddMatch_UpdatesHeroStats()
        {
            var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json");
            var store = new JsonStatsStore(path);

            store.AddMatch(new MatchRecord { MatchId = "1", Hero = "Chenvaala", Placement = 2 });
            store.AddMatch(new MatchRecord { MatchId = "2", Hero = "Chenvaala", Placement = 6 });
            store.AddMatch(new MatchRecord { MatchId = "3", Hero = "Chenvaala", Placement = 1 });

            var stats = store.GetHeroStats("chenvaala");

            Assert.Equal(3, stats.Games);
            Assert.Equal(3.0, stats.AveragePlacement);
            Assert.Equal(2.0 / 3.0, stats.Top4Rate);
            Assert.Equal(1.0 / 3.0, stats.Top1Rate);

            File.Delete(path);
        }

        [Fact]
        public void AddTurn_PersistsWithoutThrowing()
        {
            var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json");
            var store = new JsonStatsStore(path);

            store.AddTurn(new TurnRecord
            {
                MatchId = "match-1",
                Turn = 4,
                Gold = 7,
                TavernTier = 2,
                AdviceAction = AdviceAction.Level,
                ObservedAction = "level"
            });

            Assert.Empty(store.GetRecentMatches(5));

            File.Delete(path);
        }
    }
}
```

- [ ] **Step 4: Run stats tests**

Run:

```powershell
dotnet test tests/BattlegroundHelper.Core.Tests/BattlegroundHelper.Core.Tests.csproj --filter JsonStatsStoreTests
```

Expected: both tests pass.

- [ ] **Step 5: Commit stats store**

Run:

```powershell
git add src/BattlegroundHelper.Core tests/BattlegroundHelper.Core.Tests
git commit -m "feat: add local JSON stats store"
```

---

### Task 6: Add Backend Advice API

**Files:**
- Modify: `src/BattlegroundHelper.Api/Program.cs`
- Create: `src/BattlegroundHelper.Api/Services/MetaPath.cs`
- Test: `tests/BattlegroundHelper.Api.Tests/AdviceApiTests.cs`

- [ ] **Step 1: Add backend meta path helper**

Create `src/BattlegroundHelper.Api/Services/MetaPath.cs` with:

```csharp
using System.IO;

namespace BattlegroundHelper.Api.Services
{
    public static class MetaPath
    {
        public static string Resolve(string contentRootPath)
        {
            var current = new DirectoryInfo(contentRootPath);
            while (current != null)
            {
                var candidate = Path.Combine(current.FullName, "data", "meta", "35.2", "meta.json");
                if (File.Exists(candidate))
                    return candidate;

                current = current.Parent;
            }

            throw new FileNotFoundException("Could not find data/meta/35.2/meta.json from content root.", contentRootPath);
        }
    }
}
```

- [ ] **Step 2: Replace backend `Program.cs`**

Replace `src/BattlegroundHelper.Api/Program.cs` with:

```csharp
using BattlegroundHelper.Api.Services;
using BattlegroundHelper.Core.Advice;
using BattlegroundHelper.Core.Contracts;
using BattlegroundHelper.Core.Meta;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IMetaProvider>(_ =>
{
    var metaPath = MetaPath.Resolve(builder.Environment.ContentRootPath);
    return StaticMetaProvider.FromFile(metaPath);
});
builder.Services.AddSingleton<IAdviceEngine, RuleBasedAdviceEngine>();

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapGet("/v1/meta/current", (IMetaProvider metaProvider) =>
{
    return Results.Ok(new { patch = metaProvider.Patch });
});

app.MapPost("/v1/advice", (AdviceRequest request, IAdviceEngine engine) =>
{
    var response = engine.GetAdvice(request);
    return Results.Ok(response);
});

app.Run();

public partial class Program
{
}
```

- [ ] **Step 3: Write backend endpoint tests**

Create `tests/BattlegroundHelper.Api.Tests/AdviceApiTests.cs` with:

```csharp
using System.Net;
using System.Net.Http.Json;
using BattlegroundHelper.Core.Contracts;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace BattlegroundHelper.Api.Tests
{
    public sealed class AdviceApiTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public AdviceApiTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Health_ReturnsOk()
        {
            var client = _factory.CreateClient();

            var response = await client.GetAsync("/health");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task Advice_ReturnsRuleResponse()
        {
            var client = _factory.CreateClient();
            var request = new AdviceRequest
            {
                Snapshot = new GameSnapshot
                {
                    Phase = GamePhase.HeroSelect,
                    OfferedHeroes =
                    {
                        new HeroOption { Name = "Genn, Worgen King" },
                        new HeroOption { Name = "Mister Clocksworth" }
                    }
                }
            };

            var response = await client.PostAsJsonAsync("/v1/advice", request);
            var advice = await response.Content.ReadFromJsonAsync<AdviceResponse>();

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.NotNull(advice);
            Assert.Equal(AdviceAction.PickHero, advice!.Recommendation.Action);
            Assert.Contains("Genn", advice.Recommendation.Title);
        }
    }
}
```

- [ ] **Step 4: Run backend tests**

Run:

```powershell
dotnet test tests/BattlegroundHelper.Api.Tests/BattlegroundHelper.Api.Tests.csproj
```

Expected: both tests pass.

- [ ] **Step 5: Run backend locally**

Run:

```powershell
dotnet run --project src/BattlegroundHelper.Api/BattlegroundHelper.Api.csproj
```

Expected: the app starts and logs a local URL. Stop it with `Ctrl+C` after confirming startup.

- [ ] **Step 6: Commit backend API**

Run:

```powershell
git add src/BattlegroundHelper.Api tests/BattlegroundHelper.Api.Tests
git commit -m "feat: add advice backend API"
```

---

### Task 7: Add Plugin Backend Client And Offline Fallback

**Files:**
- Create: `src/BattlegroundHelper.Plugin/Client/IAdviceClient.cs`
- Create: `src/BattlegroundHelper.Plugin/Client/BackendAdviceClient.cs`
- Create: `src/BattlegroundHelper.Plugin/Client/FallbackAdviceClient.cs`
- Create: `src/BattlegroundHelper.Plugin/PluginPaths.cs`

- [ ] **Step 1: Add plugin paths**

Create `src/BattlegroundHelper.Plugin/PluginPaths.cs` with:

```csharp
using System;
using System.IO;

namespace BattlegroundHelper.Plugin
{
    internal static class PluginPaths
    {
        public static string DataDirectory
        {
            get
            {
                var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                var path = Path.Combine(appData, "BattlegroundHelper");
                Directory.CreateDirectory(path);
                return path;
            }
        }

        public static string StatsPath => Path.Combine(DataDirectory, "stats.json");
    }
}
```

- [ ] **Step 2: Add advice client interface**

Create `src/BattlegroundHelper.Plugin/Client/IAdviceClient.cs` with:

```csharp
using System.Threading;
using System.Threading.Tasks;
using BattlegroundHelper.Core.Contracts;

namespace BattlegroundHelper.Plugin.Client
{
    internal interface IAdviceClient
    {
        Task<AdviceResponse> GetAdviceAsync(AdviceRequest request, CancellationToken cancellationToken);
    }
}
```

- [ ] **Step 3: Add backend HTTP client**

Create `src/BattlegroundHelper.Plugin/Client/BackendAdviceClient.cs` with:

```csharp
using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using BattlegroundHelper.Core.Contracts;

namespace BattlegroundHelper.Plugin.Client
{
    internal sealed class BackendAdviceClient : IAdviceClient
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        public BackendAdviceClient(string baseUrl)
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(baseUrl),
                Timeout = TimeSpan.FromSeconds(2)
            };
        }

        public async Task<AdviceResponse> GetAdviceAsync(AdviceRequest request, CancellationToken cancellationToken)
        {
            var json = JsonSerializer.Serialize(request);
            using (var content = new StringContent(json, Encoding.UTF8, "application/json"))
            using (var response = await _httpClient.PostAsync("/v1/advice", content, cancellationToken).ConfigureAwait(false))
            {
                response.EnsureSuccessStatusCode();
                var body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                return JsonSerializer.Deserialize<AdviceResponse>(body, _jsonOptions) ?? new AdviceResponse();
            }
        }
    }
}
```

- [ ] **Step 4: Add fallback client**

Create `src/BattlegroundHelper.Plugin/Client/FallbackAdviceClient.cs` with:

```csharp
using System.Threading;
using System.Threading.Tasks;
using BattlegroundHelper.Core.Advice;
using BattlegroundHelper.Core.Contracts;
using BattlegroundHelper.Core.Meta;

namespace BattlegroundHelper.Plugin.Client
{
    internal sealed class FallbackAdviceClient : IAdviceClient
    {
        private readonly IAdviceEngine _engine;

        public FallbackAdviceClient()
        {
            var meta = StaticMetaProvider.FromJson(@"{ ""patch"": ""35.2"", ""heroes"": [] }");
            _engine = new RuleBasedAdviceEngine(meta);
        }

        public Task<AdviceResponse> GetAdviceAsync(AdviceRequest request, CancellationToken cancellationToken)
        {
            return Task.FromResult(_engine.GetAdvice(request));
        }
    }
}
```

- [ ] **Step 5: Build non-plugin projects and plugin with HDT reference**

Run:

```powershell
dotnet build src/BattlegroundHelper.Core/BattlegroundHelper.Core.csproj
dotnet build src/BattlegroundHelper.Api/BattlegroundHelper.Api.csproj
```

Expected: both builds pass.

If HDT is installed, also run with the local HDT executable path:

```powershell
$env:HDT_REFERENCE_PATH="$env:LOCALAPPDATA\HearthstoneDeckTracker\app-1.51.9\HearthstoneDeckTracker.exe"
dotnet build src/BattlegroundHelper.Plugin/BattlegroundHelper.Plugin.csproj
```

Expected: plugin builds when `HDT_REFERENCE_PATH` points to the actual installed HDT executable. If the installed app folder differs, replace `app-1.51.9` with the newest `app-*` folder.

- [ ] **Step 6: Commit plugin clients**

Run:

```powershell
git add src/BattlegroundHelper.Plugin
git commit -m "feat: add plugin advice clients"
```

---

### Task 8: Add HDT Plugin Shell And Debug Snapshot Capture

**Files:**
- Create: `src/BattlegroundHelper.Plugin/BattlegroundHelperPlugin.cs`
- Create: `src/BattlegroundHelper.Plugin/Hdt/HdtDebugSnapshotWriter.cs`
- Create: `docs/dev/hdt-plugin-setup.md`

- [ ] **Step 1: Add debug snapshot writer**

Create `src/BattlegroundHelper.Plugin/Hdt/HdtDebugSnapshotWriter.cs` with:

```csharp
using System;
using System.IO;
using System.Reflection;
using System.Text;

namespace BattlegroundHelper.Plugin.Hdt
{
    internal sealed class HdtDebugSnapshotWriter
    {
        private readonly string _path;

        public HdtDebugSnapshotWriter(string path)
        {
            _path = path;
        }

        public void WriteObjectShape(string label, object value)
        {
            var builder = new StringBuilder();
            builder.AppendLine("Label: " + label);
            builder.AppendLine("CapturedAtUtc: " + DateTimeOffset.UtcNow.ToString("O"));

            if (value == null)
            {
                builder.AppendLine("Value: null");
            }
            else
            {
                builder.AppendLine("Type: " + value.GetType().FullName);
                foreach (var property in value.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public))
                {
                    object propertyValue;
                    try
                    {
                        propertyValue = property.GetValue(value, null);
                    }
                    catch (Exception ex)
                    {
                        propertyValue = "read-error: " + ex.GetType().Name;
                    }

                    builder.AppendLine(property.Name + " = " + (propertyValue ?? "null"));
                }
            }

            File.AppendAllText(_path, builder.ToString() + Environment.NewLine);
        }
    }
}
```

- [ ] **Step 2: Add plugin shell**

Create `src/BattlegroundHelper.Plugin/BattlegroundHelperPlugin.cs` with:

```csharp
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Controls;
using BattlegroundHelper.Core.Contracts;
using BattlegroundHelper.Plugin.Client;
using BattlegroundHelper.Plugin.Hdt;
using Hearthstone_Deck_Tracker.API;
using Hearthstone_Deck_Tracker.Plugins;

namespace BattlegroundHelper.Plugin
{
    public sealed class BattlegroundHelperPlugin : IPlugin
    {
        private bool _enabled;
        private IAdviceClient _fallbackClient = new FallbackAdviceClient();
        private HdtDebugSnapshotWriter? _debugWriter;

        public string Name => "Battleground Helper";
        public string Description => "Battlegrounds overlay, stats, and economy advice helper.";
        public string ButtonText => "Capture Debug Snapshot";
        public string Author => "Battleground Helper";
        public Version Version => new Version(0, 1, 0);
        public MenuItem? MenuItem => null;

        public void OnLoad()
        {
            _enabled = true;
            _debugWriter = new HdtDebugSnapshotWriter(System.IO.Path.Combine(PluginPaths.DataDirectory, "hdt-debug-shape.txt"));
            GameEvents.OnGameStart.Add(OnGameStart);
            GameEvents.OnGameEnd.Add(OnGameEnd);
        }

        public void OnUnload()
        {
            _enabled = false;
            GameEvents.OnGameStart.Remove(OnGameStart);
            GameEvents.OnGameEnd.Remove(OnGameEnd);
        }

        public void OnButtonPress()
        {
            if (!_enabled || _debugWriter == null)
                return;

            _debugWriter.WriteObjectShape("Core.Game", Core.Game);
            _debugWriter.WriteObjectShape("Core.Game.Player", Core.Game?.Player);
            _debugWriter.WriteObjectShape("Core.Game.Opponent", Core.Game?.Opponent);
        }

        public void OnUpdate()
        {
        }

        private void OnGameStart()
        {
            if (!_enabled)
                return;

            _ = RequestSmokeAdviceAsync();
        }

        private void OnGameEnd()
        {
            if (!_enabled)
                return;

            _debugWriter?.WriteObjectShape("GameEnd.Core.Game", Core.Game);
        }

        private async Task RequestSmokeAdviceAsync()
        {
            var request = new AdviceRequest
            {
                Snapshot = new GameSnapshot
                {
                    MatchId = Guid.NewGuid().ToString("N"),
                    Patch = "35.2",
                    Phase = GamePhase.Recruit,
                    Turn = 1,
                    Gold = 3,
                    TavernTier = 1,
                    Hero = "Unknown",
                    Shop =
                    {
                        new ShopItem { Name = "MVP Smoke Minion", Attack = 2, Health = 3, TavernTier = 1 }
                    }
                }
            };

            await _fallbackClient.GetAdviceAsync(request, CancellationToken.None).ConfigureAwait(false);
        }
    }
}
```

- [ ] **Step 3: Add HDT setup document**

Create `docs/dev/hdt-plugin-setup.md` with:

```markdown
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
```

- [ ] **Step 4: Build plugin with HDT reference**

Run:

```powershell
$app = Get-ChildItem "$env:LOCALAPPDATA\HearthstoneDeckTracker" -Directory -Filter "app-*" | Sort-Object Name -Descending | Select-Object -First 1
$env:HDT_REFERENCE_PATH = Join-Path $app.FullName "HearthstoneDeckTracker.exe"
dotnet build src/BattlegroundHelper.Plugin/BattlegroundHelper.Plugin.csproj
```

Expected: plugin builds. If it fails because the HDT namespace or event method names changed, inspect the referenced HDT assembly and update only `BattlegroundHelperPlugin.cs`; keep the core contracts unchanged.

- [ ] **Step 5: Commit plugin shell**

Run:

```powershell
git add src/BattlegroundHelper.Plugin docs/dev/hdt-plugin-setup.md
git commit -m "feat: add HDT plugin shell"
```

---

### Task 9: Add MVP Overlay Window

**Files:**
- Create: `src/BattlegroundHelper.Plugin/Overlay/AdviceOverlayWindow.xaml`
- Create: `src/BattlegroundHelper.Plugin/Overlay/AdviceOverlayWindow.xaml.cs`
- Modify: `src/BattlegroundHelper.Plugin/BattlegroundHelperPlugin.cs`

- [ ] **Step 1: Add overlay XAML**

Create `src/BattlegroundHelper.Plugin/Overlay/AdviceOverlayWindow.xaml` with:

```xml
<Window x:Class="BattlegroundHelper.Plugin.Overlay.AdviceOverlayWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Battleground Helper"
        Width="360"
        Height="170"
        Topmost="True"
        WindowStyle="ToolWindow"
        ResizeMode="NoResize"
        Background="#F4F0E8"
        ShowInTaskbar="False">
    <Border Padding="12" BorderBrush="#2F2A24" BorderThickness="1">
        <StackPanel>
            <TextBlock x:Name="TitleText"
                       FontSize="16"
                       FontWeight="Bold"
                       Foreground="#1F1A16"
                       Text="Battleground Helper" />
            <TextBlock x:Name="ActionText"
                       Margin="0,8,0,0"
                       FontSize="14"
                       FontWeight="SemiBold"
                       Foreground="#2B5C7A"
                       Text="Waiting for game state" />
            <TextBlock x:Name="ReasonText"
                       Margin="0,6,0,0"
                       TextWrapping="Wrap"
                       Foreground="#3A332C"
                       Text="The overlay will show economy and tempo advice during Battlegrounds." />
            <TextBlock x:Name="MetaText"
                       Margin="0,8,0,0"
                       FontSize="12"
                       Foreground="#6E6258"
                       Text="Offline fallback ready" />
        </StackPanel>
    </Border>
</Window>
```

- [ ] **Step 2: Add overlay code-behind**

Create `src/BattlegroundHelper.Plugin/Overlay/AdviceOverlayWindow.xaml.cs` with:

```csharp
using System;
using System.Windows;
using BattlegroundHelper.Core.Contracts;

namespace BattlegroundHelper.Plugin.Overlay
{
    public partial class AdviceOverlayWindow : Window
    {
        public AdviceOverlayWindow()
        {
            InitializeComponent();
        }

        public void Render(AdviceResponse response)
        {
            if (!Dispatcher.CheckAccess())
            {
                Dispatcher.Invoke(() => Render(response));
                return;
            }

            TitleText.Text = "Battleground Helper";
            ActionText.Text = response.Recommendation.Title;
            ReasonText.Text = response.Recommendation.Reason;
            MetaText.Text = $"Action: {response.Recommendation.Action} | Confidence: {Math.Round(response.Recommendation.Confidence * 100)}% | Hero Tier: {response.Meta.HeroTier}";
        }
    }
}
```

- [ ] **Step 3: Wire overlay into plugin**

Modify `src/BattlegroundHelper.Plugin/BattlegroundHelperPlugin.cs`:

Add this using:

```csharp
using BattlegroundHelper.Plugin.Overlay;
```

Add this field:

```csharp
private AdviceOverlayWindow? _overlay;
```

In `OnLoad()`, after `_debugWriter = ...`, add:

```csharp
_overlay = new AdviceOverlayWindow();
_overlay.Show();
```

In `OnUnload()`, before removing events, add:

```csharp
_overlay?.Close();
_overlay = null;
```

In `RequestSmokeAdviceAsync()`, replace the final `await` line with:

```csharp
var advice = await _fallbackClient.GetAdviceAsync(request, CancellationToken.None).ConfigureAwait(false);
_overlay?.Render(advice);
```

- [ ] **Step 4: Build plugin**

Run:

```powershell
$app = Get-ChildItem "$env:LOCALAPPDATA\HearthstoneDeckTracker" -Directory -Filter "app-*" | Sort-Object Name -Descending | Select-Object -First 1
$env:HDT_REFERENCE_PATH = Join-Path $app.FullName "HearthstoneDeckTracker.exe"
dotnet build src/BattlegroundHelper.Plugin/BattlegroundHelper.Plugin.csproj
```

Expected: plugin builds and includes XAML-generated files.

- [ ] **Step 5: Commit overlay**

Run:

```powershell
git add src/BattlegroundHelper.Plugin
git commit -m "feat: add MVP advice overlay"
```

---

### Task 10: Add Final Verification And MVP Notes

**Files:**
- Create: `docs/dev/mvp-verification.md`

- [ ] **Step 1: Add verification document**

Create `docs/dev/mvp-verification.md` with:

```markdown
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
```

- [ ] **Step 2: Run full automated verification**

Run:

```powershell
dotnet test tests/BattlegroundHelper.Core.Tests/BattlegroundHelper.Core.Tests.csproj
dotnet test tests/BattlegroundHelper.Api.Tests/BattlegroundHelper.Api.Tests.csproj
dotnet build src/BattlegroundHelper.Api/BattlegroundHelper.Api.csproj
```

Expected: all commands pass.

- [ ] **Step 3: Run plugin build if HDT is installed**

Run:

```powershell
$app = Get-ChildItem "$env:LOCALAPPDATA\HearthstoneDeckTracker" -Directory -Filter "app-*" | Sort-Object Name -Descending | Select-Object -First 1
$env:HDT_REFERENCE_PATH = Join-Path $app.FullName "HearthstoneDeckTracker.exe"
dotnet build src/BattlegroundHelper.Plugin/BattlegroundHelper.Plugin.csproj
```

Expected: plugin builds. If HDT is not installed, record that plugin build was skipped due to missing local HDT installation.

- [ ] **Step 4: Commit verification docs**

Run:

```powershell
git add docs/dev/mvp-verification.md
git commit -m "docs: add MVP verification checklist"
```

---

## Plan Self-Review

Spec coverage:

- HDT plugin client: covered by Tasks 7, 8, and 9.
- Advice backend: covered by Task 6.
- Core snapshot and response schemas: covered by Task 2.
- Rule-based advice: covered by Task 4.
- Static meta cache: covered by Task 3.
- Local-first stats: covered by Task 5.
- Offline fallback: covered by Task 7.
- OpenAI-compatible future path: represented by backend-owned provider boundary in the plan header and by keeping provider access out of the plugin.
- Safety boundaries: covered in `docs/dev/mvp-verification.md`.

Known follow-up after this plan:

- Map live HDT Battlegrounds objects into `GameSnapshot` using the debug dump captured in Task 8.
- Replace the smoke snapshot with live hero select and recruit snapshots.
- Add backend configuration for a hosted URL and user opt-in telemetry.
