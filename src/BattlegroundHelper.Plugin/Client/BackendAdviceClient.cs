using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using BattlegroundHelper.Core.Contracts;

namespace BattlegroundHelper.Plugin.Client
{
    internal sealed class BackendAdviceClient : IAdviceClient
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        public BackendAdviceClient(string baseUrl)
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(baseUrl),
                Timeout = TimeSpan.FromSeconds(2)
            };
        }

        public async Task<AdviceResponse> GetAdviceAsync(AdviceRequest request, CancellationToken cancellationToken)
        {
            var json = JsonSerializer.Serialize(request);
            using (var content = new StringContent(json, Encoding.UTF8, "application/json"))
            using (var response = await _httpClient.PostAsync("/v1/advice", content, cancellationToken).ConfigureAwait(false))
            {
                response.EnsureSuccessStatusCode();
                var body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                return JsonSerializer.Deserialize<AdviceResponse>(body, _jsonOptions) ?? new AdviceResponse();
            }
        }
    }
}
