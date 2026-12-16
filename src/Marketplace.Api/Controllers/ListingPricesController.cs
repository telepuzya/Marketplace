using Marketplace.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Api.Controllers;

[ApiController]
[Route("api/listings/{id:int}/price")]
public class ListingPricesController(IListingPriceService prices) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(int id, [FromQuery] string currency, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(currency) || currency.Length != 3)
        {
            return BadRequest(new { error = "Вкажіть тризначний код валюти, наприклад USD." });
        }

        var result = await prices.GetConvertedPriceAsync(id, currency.ToUpperInvariant(), cancellationToken);

        if (result is null)
        {
            return NotFound();
        }

        if (result.ConvertedPrice is null)
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new { error = "Курс валют тимчасово недоступний." });
        }

        return Ok(result);
    }
}
