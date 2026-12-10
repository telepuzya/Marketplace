namespace Marketplace.Api.Models;

public class Message
{
    public int Id { get; set; }

    public int ListingId { get; set; }

    public Listing Listing { get; set; } = null!;

    public int SenderId { get; set; }

    public User Sender { get; set; } = null!;

    public int RecipientId { get; set; }

    public User Recipient { get; set; } = null!;

    public string Body { get; set; } = string.Empty;

    public DateTime SentAt { get; set; }
}
