using Marketplace.Api.Contracts;
using Marketplace.Api.Models;
using Marketplace.Api.Repositories;

namespace Marketplace.Api.Services;

public class ListingService(IListingRepository listings) : IListingService
{
    public async Task<IReadOnlyList<ListingDto>> GetPublishedAsync(int? categoryId, CancellationToken cancellationToken)
    {
        var items = await listings.GetPublishedAsync(categoryId, cancellationToken);

        return items.Select(ToDto).ToList();
    }

    public async Task<ListingDto?> GetPublishedByIdAsync(int id, CancellationToken cancellationToken)
    {
        var listing = await listings.GetPublishedByIdAsync(id, cancellationToken);

        return listing is null ? null : ToDto(listing);
    }

    private static ListingDto ToDto(Listing listing) =>
        new(
            listing.Id,
            listing.Title,
            listing.Description,
            listing.Price,
            listing.Status.ToString(),
            listing.CategoryId,
            listing.Category.Name,
            listing.Seller.DisplayName,
            listing.CreatedAt);
}
