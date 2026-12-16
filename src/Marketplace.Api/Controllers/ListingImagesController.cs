using Marketplace.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Api.Controllers;

[ApiController]
[Route("api/listings")]
public class ListingImagesController(IListingImageService images) : ControllerBase
{
    [HttpPost("{listingId:int}/images")]
    [Authorize(Roles = "Seller,Admin")]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<IActionResult> Upload(int listingId, IFormFile? file, CancellationToken cancellationToken)
    {
        if (file is null)
        {
            return BadRequest(new { error = "Файл не передано." });
        }

        var result = await images.UploadAsync(listingId, file, cancellationToken);

        return result.Status switch
        {
            ImageUploadStatus.Created => Created(result.Image!.Url, result.Image),
            ImageUploadStatus.ListingNotFound => NotFound(),
            ImageUploadStatus.EmptyFile => BadRequest(new { error = "Файл порожній." }),
            ImageUploadStatus.TooLarge => StatusCode(StatusCodes.Status413PayloadTooLarge),
            ImageUploadStatus.UnsupportedType => StatusCode(StatusCodes.Status415UnsupportedMediaType),
            _ => BadRequest()
        };
    }

    [HttpGet("images/{fileName}")]
    public async Task<IActionResult> Get(string fileName, CancellationToken cancellationToken)
    {
        var file = await images.GetAsync(fileName, cancellationToken);

        return file is null ? NotFound() : File(file.Value.Content, file.Value.ContentType);
    }
}
