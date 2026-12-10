namespace Marketplace.Api.Contracts;

public sealed record ListingDto(
    int Id,
    string Title,
    string Description,
    decimal Price,
    string Status,
    int CategoryId,
    string CategoryName,
    string SellerName,
    DateTime CreatedAt);
