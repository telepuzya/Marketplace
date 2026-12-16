namespace Marketplace.Api.Services;

public interface ICurrencyConverter
{
    Task<decimal?> GetRateAsync(string fromCurrency, string toCurrency, CancellationToken cancellationToken);
}
