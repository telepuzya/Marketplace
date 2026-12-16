using Marketplace.Api.Models;

namespace Marketplace.Api.Repositories;

public interface IListingImageRepository
{
    Task<bool> ListingExistsAsync(int listingId, CancellationToken cancellationToken);

    Task AddAsync(ListingImage image, CancellationToken cancellationToken);

    Task<ListingImage?> GetByFileNameAsync(string fileName, CancellationToken cancellationToken);
}
