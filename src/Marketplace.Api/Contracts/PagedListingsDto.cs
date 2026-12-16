namespace Marketplace.Api.Contracts;

public sealed record PagedListingsDto(
    IReadOnlyList<ListingDto> Items,
    int Total,
    int Page,
    int PageSize);
