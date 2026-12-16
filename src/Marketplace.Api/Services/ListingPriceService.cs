using Marketplace.Api.Contracts;

namespace Marketplace.Api.Services;

public class ListingPriceService(IListingService listings, ICurrencyConverter converter) : IListingPriceService
{
    private const string BaseCurrency = "UAH";

    public async Task<ConvertedPriceDto?> GetConvertedPriceAsync(
        int listingId,
        string currency,
        CancellationToken cancellationToken)
    {
        var listing = await listings.GetPublishedByIdAsync(listingId, cancellationToken);
        if (listing is null)
        {
            return null;
        }

        var rate = await converter.GetRateAsync(BaseCurrency, currency, cancellationToken);
        var converted = rate is null ? (decimal?)null : Math.Round(listing.Price * rate.Value, 2);

        return new ConvertedPriceDto(
            listing.Id,
            listing.Price,
            BaseCurrency,
            currency,
            converted,
            DateTime.UtcNow);
    }
}
