using Microsoft.Extensions.Caching.Memory;

namespace Marketplace.Api.Services;

public sealed class CachedCurrencyConverter(IExchangeRateProvider provider, IMemoryCache cache) : ICurrencyConverter
{
    private static readonly TimeSpan RateLifetime = TimeSpan.FromHours(1);

    public async Task<decimal?> GetRateAsync(string fromCurrency, string toCurrency, CancellationToken cancellationToken)
    {
        var key = $"rate:{fromCurrency}:{toCurrency}";

        try
        {
            return await cache.GetOrCreateAsync(key, async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = RateLifetime;

                return await provider.GetRateAsync(fromCurrency, toCurrency, cancellationToken);
            });
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }
}
