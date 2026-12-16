using System.Net.Http.Json;
using Marketplace.Api.Services;

namespace Marketplace.Api.Integrations;

public sealed class ExchangeRateApiClient(HttpClient http) : IExchangeRateProvider
{
    public async Task<decimal?> GetRateAsync(string fromCurrency, string toCurrency, CancellationToken cancellationToken)
    {
        var response = await http.GetFromJsonAsync<RatesResponse>(fromCurrency, cancellationToken);

        return response is not null && response.Rates.TryGetValue(toCurrency, out var rate) ? rate : null;
    }

    public sealed record RatesResponse(Dictionary<string, decimal> Rates);
}
