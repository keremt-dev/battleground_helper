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
