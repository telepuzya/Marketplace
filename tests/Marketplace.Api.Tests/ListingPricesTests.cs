using System.Net;
using Xunit;

namespace Marketplace.Api.Tests;

public class ListingPricesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Price_for_unknown_listing_returns_not_found()
    {
        var response = await _client.GetAsync("/api/listings/9999/price?currency=USD");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Price_with_invalid_currency_returns_bad_request()
    {
        var response = await _client.GetAsync("/api/listings/1/price?currency=US");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
