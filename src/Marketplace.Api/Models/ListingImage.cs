namespace Marketplace.Api.Models;

public class ListingImage
{
    public int Id { get; set; }

    public string FileName { get; set; } = string.Empty;

    public string ContentType { get; set; } = string.Empty;

    public long SizeBytes { get; set; }

    public DateTime CreatedAt { get; set; }

    public int ListingId { get; set; }

    public Listing Listing { get; set; } = null!;
}
