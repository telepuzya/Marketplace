namespace Marketplace.Api.Contracts;

public sealed record ConvertedPriceDto(
    int ListingId,
    decimal Price,
    string BaseCurrency,
    string Currency,
    decimal? ConvertedPrice,
    DateTime CalculatedAt);
