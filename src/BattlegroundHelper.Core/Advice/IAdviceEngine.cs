using BattlegroundHelper.Core.Contracts;

namespace BattlegroundHelper.Core.Advice
{
    public interface IAdviceEngine
    {
        AdviceResponse GetAdvice(AdviceRequest request);
    }
}
