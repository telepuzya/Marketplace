using System.Security.Claims;
using Marketplace.Api.Contracts;
using Marketplace.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace Marketplace.Api.Controllers;

[ApiController]
[Route("api/listings")]
public class ListingsController(IListingService listings) : ControllerBase
{
    private const int MaxPageSize = 100;

    [HttpGet]
    [OutputCache(Duration = 60, VaryByQueryKeys = new[] { "categoryId", "page", "pageSize" })]
    public async Task<ActionResult<PagedListingsDto>> GetPublished(
        [FromQuery] int? categoryId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = new ListingQuery(categoryId, Math.Max(page, 1), Math.Clamp(pageSize, 1, MaxPageSize));

        return Ok(await listings.GetPublishedAsync(query, cancellationToken));
    }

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

    [HttpPost]
    [Authorize(Roles = "Seller,Admin")]
    public async Task<ActionResult<ListingDto>> Create(
        [FromBody] CreateListingRequest request,
        CancellationToken cancellationToken)
    {
        var sellerId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var listing = await listings.CreateAsync(sellerId, request, cancellationToken);

        return listing is null
            ? BadRequest(new { error = "Категорію не знайдено." })
            : StatusCode(StatusCodes.Status201Created, listing);
    }
}
