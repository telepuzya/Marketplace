namespace Marketplace.Api.Contracts;

public sealed record ListingQuery(int? CategoryId, int Page, int PageSize);
