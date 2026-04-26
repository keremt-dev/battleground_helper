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
