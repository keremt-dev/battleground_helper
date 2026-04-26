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
