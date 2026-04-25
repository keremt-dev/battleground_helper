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
