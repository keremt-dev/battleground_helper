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
