using Marketplace.Api.Data;
using Marketplace.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.Api.Repositories;

public class ListingImageRepository(AppDbContext db) : IListingImageRepository
{
    public Task<bool> ListingExistsAsync(int listingId, CancellationToken cancellationToken) =>
        db.Listings.AnyAsync(listing => listing.Id == listingId, cancellationToken);

    public async Task AddAsync(ListingImage image, CancellationToken cancellationToken)
    {
        db.ListingImages.Add(image);
        await db.SaveChangesAsync(cancellationToken);
    }

    public Task<ListingImage?> GetByFileNameAsync(string fileName, CancellationToken cancellationToken) =>
        db.ListingImages.AsNoTracking().FirstOrDefaultAsync(image => image.FileName == fileName, cancellationToken);
}
