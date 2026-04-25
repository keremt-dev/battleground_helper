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

        [Fact]
        public void Recruit_NullCollectionsDoesNotThrowAndHolds()
        {
            var engine = CreateEngine();
            var request = new AdviceRequest
            {
                Snapshot = new GameSnapshot
                {
                    Phase = GamePhase.Recruit,
                    Hero = "Chenvaala",
                    Board = null!,
                    Shop = null!,
                    TripleCandidates = null!
                }
            };

            var response = engine.GetAdvice(request);

            Assert.Equal(AdviceAction.Hold, response.Recommendation.Action);
        }

        [Fact]
        public void HeroSelect_NullOfferedHeroesReturnsFallbackPickHeroAdvice()
        {
            var engine = CreateEngine();
            var request = new AdviceRequest
            {
                Snapshot = new GameSnapshot
                {
                    Phase = GamePhase.HeroSelect,
                    OfferedHeroes = null!
                }
            };

            var response = engine.GetAdvice(request);

            Assert.Equal(AdviceAction.PickHero, response.Recommendation.Action);
            Assert.Equal("Pick your strongest comfort hero", response.Recommendation.Title);
            Assert.Equal("C", response.Meta.HeroTier);
        }

        [Fact]
        public void MutatingSuggestedDirectionsDoesNotAffectLaterResponse()
        {
            var engine = CreateEngine();
            var request = new AdviceRequest
            {
                Snapshot = new GameSnapshot
                {
                    Phase = GamePhase.HeroSelect,
                    OfferedHeroes =
                    {
                        new HeroOption { Name = "Chenvaala" }
                    }
                }
            };

            var first = engine.GetAdvice(request);
            first.Meta.SuggestedDirections.Add("Mutated");

            var second = engine.GetAdvice(request);

            Assert.Equal(new[] { "Elemental" }, second.Meta.SuggestedDirections);
        }
    }
}
