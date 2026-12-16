using Marketplace.Api.Contracts;
using Marketplace.Api.Models;

namespace Marketplace.Api.Repositories;

public interface IListingRepository
{
    Task<(IReadOnlyList<Listing> Items, int Total)> GetPublishedAsync(ListingQuery query, CancellationToken cancellationToken);

    Task<Listing?> GetPublishedByIdAsync(int id, CancellationToken cancellationToken);

    Task<bool> CategoryExistsAsync(int categoryId, CancellationToken cancellationToken);

    Task<Listing> AddAsync(Listing listing, CancellationToken cancellationToken);

    Task<ListingOwnership?> GetOwnershipAsync(int id, CancellationToken cancellationToken);

    Task<bool> UpdateAsync(int id, UpdateListingRequest request, CancellationToken cancellationToken);
}
