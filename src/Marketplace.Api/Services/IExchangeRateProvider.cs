namespace Marketplace.Api.Services;

public interface IExchangeRateProvider
{
    Task<decimal?> GetRateAsync(string fromCurrency, string toCurrency, CancellationToken cancellationToken);
}
