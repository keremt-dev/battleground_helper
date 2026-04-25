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
