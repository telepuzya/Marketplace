using Marketplace.Api.Data;
using Marketplace.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.Api.Repositories;

public class ListingRepository(AppDbContext db) : IListingRepository
{
    public async Task<IReadOnlyList<Listing>> GetPublishedAsync(int? categoryId, CancellationToken cancellationToken) =>
        await db.Listings
            .AsNoTracking()
            .Include(listing => listing.Category)
            .Include(listing => listing.Seller)
            .Where(listing => listing.Status == ListingStatus.Published)
            .Where(listing => categoryId == null || listing.CategoryId == categoryId)
            .OrderByDescending(listing => listing.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task<Listing?> GetPublishedByIdAsync(int id, CancellationToken cancellationToken) =>
        await db.Listings
            .AsNoTracking()
            .Include(listing => listing.Category)
            .Include(listing => listing.Seller)
            .FirstOrDefaultAsync(
                listing => listing.Id == id && listing.Status == ListingStatus.Published,
                cancellationToken);
}
