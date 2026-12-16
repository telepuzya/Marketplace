using Marketplace.Api.Contracts;
using Marketplace.Api.Models;
using Marketplace.Api.Repositories;
using Marketplace.Api.Storage;

namespace Marketplace.Api.Services;

public class ListingImageService(IListingImageRepository images, IFileStorage storage) : IListingImageService
{
    private const long MaxBytes = 5 * 1024 * 1024;

    private static readonly byte[] PngSignature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

    public async Task<ImageUploadResult> UploadAsync(int listingId, IFormFile file, CancellationToken cancellationToken)
    {
        if (!await images.ListingExistsAsync(listingId, cancellationToken))
        {
            return new ImageUploadResult(ImageUploadStatus.ListingNotFound, null);
        }

        if (file.Length == 0)
        {
            return new ImageUploadResult(ImageUploadStatus.EmptyFile, null);
        }

        if (file.Length > MaxBytes)
        {
            return new ImageUploadResult(ImageUploadStatus.TooLarge, null);
        }

        var format = await DetectFormatAsync(file, cancellationToken);
        if (format is null)
        {
            return new ImageUploadResult(ImageUploadStatus.UnsupportedType, null);
        }

        await using var source = file.OpenReadStream();
        var fileName = await storage.SaveAsync(source, format.Value.Extension, cancellationToken);

        var image = new ListingImage
        {
            FileName = fileName,
            ContentType = format.Value.ContentType,
            SizeBytes = file.Length,
            CreatedAt = DateTime.UtcNow,
            ListingId = listingId
        };
        await images.AddAsync(image, cancellationToken);

        var dto = new ListingImageDto(
            image.Id,
            $"/api/listings/images/{fileName}",
            image.ContentType,
            image.SizeBytes,
            image.CreatedAt);

        return new ImageUploadResult(ImageUploadStatus.Created, dto);
    }

    public async Task<(Stream Content, string ContentType)?> GetAsync(string fileName, CancellationToken cancellationToken)
    {
        var image = await images.GetByFileNameAsync(fileName, cancellationToken);
        if (image is null)
        {
            return null;
        }

        var stream = await storage.OpenReadAsync(fileName, cancellationToken);
        return stream is null ? null : (stream, image.ContentType);
    }

    private static async Task<(string Extension, string ContentType)?> DetectFormatAsync(
        IFormFile file,
        CancellationToken cancellationToken)
    {
        var header = new byte[PngSignature.Length];
        await using var probe = file.OpenReadStream();
        var read = await probe.ReadAtLeastAsync(header, 3, throwOnEndOfStream: false, cancellationToken);

        if (read >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF)
        {
            return (".jpg", "image/jpeg");
        }

        if (read >= PngSignature.Length && header.AsSpan().SequenceEqual(PngSignature))
        {
            return (".png", "image/png");
        }

        return null;
    }
}
