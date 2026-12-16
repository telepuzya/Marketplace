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

    public Task<bool> CategoryExistsAsync(int categoryId, CancellationToken cancellationToken) =>
        db.Categories.AnyAsync(category => category.Id == categoryId, cancellationToken);

    public async Task<Listing> AddAsync(Listing listing, CancellationToken cancellationToken)
    {
        db.Listings.Add(listing);
        await db.SaveChangesAsync(cancellationToken);
        await db.Entry(listing).Reference(item => item.Category).LoadAsync(cancellationToken);
        await db.Entry(listing).Reference(item => item.Seller).LoadAsync(cancellationToken);

        return listing;
    }

    public Task<ListingOwnership?> GetOwnershipAsync(int id, CancellationToken cancellationToken) =>
        db.Listings
            .AsNoTracking()
            .Where(listing => listing.Id == id)
            .Select(listing => new ListingOwnership(listing.SellerId))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<bool> UpdateAsync(int id, UpdateListingRequest request, CancellationToken cancellationToken)
    {
        var listing = await db.Listings.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (listing is null)
        {
            return false;
        }

        listing.Title = request.Title.Trim();
        listing.Description = request.Description.Trim();
        listing.Price = request.Price;
        await db.SaveChangesAsync(cancellationToken);

        return true;
    }
}
