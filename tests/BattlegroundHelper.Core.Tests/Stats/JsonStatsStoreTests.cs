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
