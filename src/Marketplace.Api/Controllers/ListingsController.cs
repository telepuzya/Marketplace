using Marketplace.Api.Contracts;
using Marketplace.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Api.Controllers;

[ApiController]
[Route("api/listings")]
public class ListingsController(IListingService listings) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ListingDto>>> GetPublished(
        [FromQuery] int? categoryId,
        CancellationToken cancellationToken) =>
        Ok(await listings.GetPublishedAsync(categoryId, cancellationToken));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ListingDto>> GetPublishedById(int id, CancellationToken cancellationToken)
    {
        var listing = await listings.GetPublishedByIdAsync(id, cancellationToken);

        if (listing is null)
        {
            return NotFound();
        }

        return Ok(listing);
    }
}
