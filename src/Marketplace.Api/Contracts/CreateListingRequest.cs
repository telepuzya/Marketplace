using System.ComponentModel.DataAnnotations;

namespace Marketplace.Api.Contracts;

public sealed record CreateListingRequest(
    [property: Required, StringLength(150, MinimumLength = 3)] string Title,
    [property: Required, StringLength(2000, MinimumLength = 10)] string Description,
    [property: Range(0.01, 1000000)] decimal Price,
    [property: Range(1, int.MaxValue)] int CategoryId);
