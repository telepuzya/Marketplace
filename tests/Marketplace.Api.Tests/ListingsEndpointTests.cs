using System.Net;
using System.Net.Http.Json;
using Marketplace.Api.Contracts;
using Xunit;

namespace Marketplace.Api.Tests;

public class ListingsEndpointTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Health_endpoint_returns_ok()
    {
        var response = await _client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Public_listings_contain_only_published_items()
    {
        var page = await _client.GetFromJsonAsync<PagedListingsDto>("/api/listings");

        Assert.NotNull(page);
        Assert.NotEmpty(page!.Items);
        Assert.All(page.Items, listing => Assert.Equal("Published", listing.Status));
    }

    [Fact]
    public async Task Listings_are_paginated()
    {
        var page = await _client.GetFromJsonAsync<PagedListingsDto>("/api/listings?page=1&pageSize=2");

        Assert.NotNull(page);
        Assert.True(page!.Items.Count <= 2);
        Assert.Equal(2, page.PageSize);
        Assert.True(page.Total >= page.Items.Count);
    }

    [Fact]
    public async Task Unknown_listing_returns_not_found()
    {
        var response = await _client.GetAsync("/api/listings/9999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
