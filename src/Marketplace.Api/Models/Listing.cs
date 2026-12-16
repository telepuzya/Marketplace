namespace Marketplace.Api.Models;

public class Listing
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public ListingStatus Status { get; set; } = ListingStatus.Draft;

    public DateTime CreatedAt { get; set; }

    public int SellerId { get; set; }

    public User Seller { get; set; } = null!;

    public int CategoryId { get; set; }

    public Category Category { get; set; } = null!;

    public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();

    public ICollection<Message> Messages { get; set; } = new List<Message>();

    public ICollection<ListingImage> Images { get; set; } = new List<ListingImage>();
}
