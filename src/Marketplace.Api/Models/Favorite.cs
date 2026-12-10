namespace Marketplace.Api.Models;

public class Favorite
{
    public int UserId { get; set; }

    public User User { get; set; } = null!;

    public int ListingId { get; set; }

    public Listing Listing { get; set; } = null!;

    public DateTime CreatedAt { get; set; }
}
