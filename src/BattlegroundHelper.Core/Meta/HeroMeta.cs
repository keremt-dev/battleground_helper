using System.Collections.Generic;

namespace BattlegroundHelper.Core.Meta
{
    public sealed class HeroMeta
    {
        public string Name { get; set; } = "";
        public string Tier { get; set; } = "C";
        public double AveragePlacement { get; set; } = 4.5;
        public double Top4Rate { get; set; } = 0.5;
        public List<string> Directions { get; set; } = new List<string>();
        public string Plan { get; set; } = "";
    }

    public sealed class MetaDocument
    {
        public int SchemaVersion { get; set; } = 1;
        public string Patch { get; set; } = "";
        public List<HeroMeta> Heroes { get; set; } = new List<HeroMeta>();
    }
}
