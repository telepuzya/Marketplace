using Marketplace.Api.Contracts;

namespace Marketplace.Api.Services;

public interface IListingService
{
    Task<PagedListingsDto> GetPublishedAsync(ListingQuery query, CancellationToken cancellationToken);

    Task<ListingDto?> GetPublishedByIdAsync(int id, CancellationToken cancellationToken);
}
