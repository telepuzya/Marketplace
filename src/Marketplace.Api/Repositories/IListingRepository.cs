using Marketplace.Api.Models;

namespace Marketplace.Api.Repositories;

public interface IListingRepository
{
    Task<IReadOnlyList<Listing>> GetPublishedAsync(int? categoryId, CancellationToken cancellationToken);

    Task<Listing?> GetPublishedByIdAsync(int id, CancellationToken cancellationToken);
}
