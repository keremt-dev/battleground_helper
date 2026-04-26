using System.Threading;
using System.Threading.Tasks;
using BattlegroundHelper.Core.Advice;
using BattlegroundHelper.Core.Contracts;
using BattlegroundHelper.Core.Meta;

namespace BattlegroundHelper.Plugin.Client
{
    internal sealed class FallbackAdviceClient : IAdviceClient
    {
        private readonly IAdviceEngine _engine;

        public FallbackAdviceClient()
        {
            var meta = StaticMetaProvider.FromJson(@"{ ""patch"": ""35.2"", ""heroes"": [] }");
            _engine = new RuleBasedAdviceEngine(meta);
        }

        public Task<AdviceResponse> GetAdviceAsync(AdviceRequest request, CancellationToken cancellationToken)
        {
            return Task.FromResult(_engine.GetAdvice(request));
        }
    }
}
