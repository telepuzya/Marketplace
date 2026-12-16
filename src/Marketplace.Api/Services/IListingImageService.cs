using Marketplace.Api.Contracts;

namespace Marketplace.Api.Services;

public enum ImageUploadStatus
{
    Created,
    ListingNotFound,
    EmptyFile,
    TooLarge,
    UnsupportedType
}

public sealed record ImageUploadResult(ImageUploadStatus Status, ListingImageDto? Image);

public interface IListingImageService
{
    Task<ImageUploadResult> UploadAsync(int listingId, IFormFile file, CancellationToken cancellationToken);

    Task<(Stream Content, string ContentType)?> GetAsync(string fileName, CancellationToken cancellationToken);
}
