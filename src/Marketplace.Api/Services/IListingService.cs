using Marketplace.Api.Contracts;

namespace Marketplace.Api.Services;

public interface IListingService
{
    Task<IReadOnlyList<ListingDto>> GetPublishedAsync(int? categoryId, CancellationToken cancellationToken);

    Task<ListingDto?> GetPublishedByIdAsync(int id, CancellationToken cancellationToken);
}
