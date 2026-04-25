namespace BattlegroundHelper.Core.Meta
{
    public interface IMetaProvider
    {
        string Patch { get; }
        HeroMeta GetHero(string heroName);
    }
}
