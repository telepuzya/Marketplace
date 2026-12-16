using Marketplace.Api.Contracts;

namespace Marketplace.Api.Services;

public interface IListingService
{
    Task<PagedListingsDto> GetPublishedAsync(ListingQuery query, CancellationToken cancellationToken);

    Task<ListingDto?> GetPublishedByIdAsync(int id, CancellationToken cancellationToken);

    Task<ListingDto?> CreateAsync(int sellerId, CreateListingRequest request, CancellationToken cancellationToken);

    Task<ListingOwnership?> GetOwnershipAsync(int id, CancellationToken cancellationToken);

    Task<bool> UpdateAsync(int id, UpdateListingRequest request, CancellationToken cancellationToken);
}
