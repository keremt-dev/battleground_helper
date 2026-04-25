using BattlegroundHelper.Core.Meta;
using System;
using System.IO;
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

        [Fact]
        public void GetHero_ReturnsSafeDefaultWhenHeroesIsNull()
        {
            var provider = StaticMetaProvider.FromJson(@"{ ""patch"": null, ""heroes"": null }");

            var hero = provider.GetHero("Not A Hero");

            Assert.Equal("", provider.Patch);
            Assert.Equal("Unknown", hero.Name);
            Assert.Equal("C", hero.Tier);
        }

        [Fact]
        public void FromJson_ThrowsInvalidOperationExceptionForBlankHeroName()
        {
            var exception = Assert.Throws<InvalidOperationException>(() => StaticMetaProvider.FromJson(@"{
              ""patch"": ""35.2"",
              ""heroes"": [
                { ""name"": "" "", ""tier"": ""A"" }
              ]
            }"));

            Assert.Contains("blank hero name", exception.Message);
        }

        [Fact]
        public void FromJson_ThrowsInvalidOperationExceptionForDuplicateHeroNameIgnoringCase()
        {
            var exception = Assert.Throws<InvalidOperationException>(() => StaticMetaProvider.FromJson(@"{
              ""patch"": ""35.2"",
              ""heroes"": [
                { ""name"": ""Chenvaala"", ""tier"": ""A"" },
                { ""name"": ""chenvaala"", ""tier"": ""B"" }
              ]
            }"));

            Assert.Contains("Duplicate hero name", exception.Message);
            Assert.Contains("chenvaala", exception.Message);
        }

        [Fact]
        public void GetHero_ReturnsFreshDefaultInstancesForUnknownHero()
        {
            var provider = StaticMetaProvider.FromJson(@"{ ""patch"": ""35.2"", ""heroes"": [] }");

            var first = provider.GetHero("Not A Hero");
            first.Directions.Add("Mutated");
            first.Plan = "Mutated";
            var second = provider.GetHero("Another Missing Hero");

            Assert.NotSame(first, second);
            Assert.DoesNotContain("Mutated", second.Directions);
            Assert.NotEqual("Mutated", second.Plan);
        }

        [Fact]
        public void GetHero_NormalizesNullDirectionsToEmptyList()
        {
            var provider = StaticMetaProvider.FromJson(@"{
              ""patch"": ""35.2"",
              ""heroes"": [
                { ""name"": ""Chenvaala"", ""directions"": null }
              ]
            }");

            var hero = provider.GetHero("Chenvaala");

            Assert.NotNull(hero.Directions);
            Assert.Empty(hero.Directions);
        }

        [Fact]
        public void FromFile_ParsesSeedMetaFile()
        {
            var path = FindSeedMetaPath();

            var provider = StaticMetaProvider.FromFile(path);

            Assert.Equal("35.2", provider.Patch);
            Assert.Equal("Genn, Worgen King", provider.GetHero("genn, worgen king").Name);
        }

        private static string FindSeedMetaPath()
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory != null)
            {
                var path = Path.Combine(directory.FullName, "data", "meta", "35.2", "meta.json");
                if (File.Exists(path))
                    return path;

                directory = directory.Parent;
            }

            throw new FileNotFoundException("Could not find data/meta/35.2/meta.json from test output directory.");
        }
    }
}
