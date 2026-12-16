using Marketplace.Api.Contracts;
using Marketplace.Api.Models;

namespace Marketplace.Api.Repositories;

public interface IListingRepository
{
    Task<(IReadOnlyList<Listing> Items, int Total)> GetPublishedAsync(ListingQuery query, CancellationToken cancellationToken);

    Task<Listing?> GetPublishedByIdAsync(int id, CancellationToken cancellationToken);
}
