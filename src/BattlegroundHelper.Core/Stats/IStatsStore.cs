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
