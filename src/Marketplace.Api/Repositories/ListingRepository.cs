using Marketplace.Api.Contracts;
using Marketplace.Api.Data;
using Marketplace.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.Api.Repositories;

public class ListingRepository(AppDbContext db) : IListingRepository
{
    public async Task<(IReadOnlyList<Listing> Items, int Total)> GetPublishedAsync(
        ListingQuery query,
        CancellationToken cancellationToken)
    {
        var published = db.Listings
            .AsNoTracking()
            .Where(listing => listing.Status == ListingStatus.Published)
            .Where(listing => query.CategoryId == null || listing.CategoryId == query.CategoryId);

        var total = await published.CountAsync(cancellationToken);

        var items = await published
            .Include(listing => listing.Category)
            .Include(listing => listing.Seller)
            .OrderByDescending(listing => listing.CreatedAt)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        return (items, total);
    }

    public async Task<Listing?> GetPublishedByIdAsync(int id, CancellationToken cancellationToken) =>
        await db.Listings
            .AsNoTracking()
            .Include(listing => listing.Category)
            .Include(listing => listing.Seller)
            .FirstOrDefaultAsync(
                listing => listing.Id == id && listing.Status == ListingStatus.Published,
                cancellationToken);
}
