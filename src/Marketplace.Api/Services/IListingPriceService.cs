using Marketplace.Api.Contracts;

namespace Marketplace.Api.Services;

public interface IListingPriceService
{
    Task<ConvertedPriceDto?> GetConvertedPriceAsync(int listingId, string currency, CancellationToken cancellationToken);
}
