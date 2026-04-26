using System.Threading;
using System.Threading.Tasks;
using BattlegroundHelper.Core.Contracts;

namespace BattlegroundHelper.Plugin.Client
{
    internal interface IAdviceClient
    {
        Task<AdviceResponse> GetAdviceAsync(AdviceRequest request, CancellationToken cancellationToken);
    }
}
