namespace Marketplace.Api.Contracts;

public sealed record ListingImageDto(
    int Id,
    string Url,
    string ContentType,
    long SizeBytes,
    DateTime CreatedAt);
