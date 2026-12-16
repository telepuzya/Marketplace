using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Marketplace.Api.Contracts;
using Xunit;

namespace Marketplace.Api.Tests;

public class ListingManagementTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Owner_can_update_own_listing()
    {
        var token = await LoginAsync("seller@example.com", "Password123!");
        var request = new HttpRequestMessage(HttpMethod.Put, "/api/listings/1")
        {
            Content = JsonContent.Create(new UpdateListingRequest("Навушники Sony WH-1000XM4", "Оновлений опис товару", 6000m))
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    [Fact]
    public async Task Buyer_cannot_update_listing()
    {
        var token = await LoginAsync("buyer@example.com", "Password123!");
        var request = new HttpRequestMessage(HttpMethod.Put, "/api/listings/1")
        {
            Content = JsonContent.Create(new UpdateListingRequest("Навушники Sony WH-1000XM4", "Оновлений опис товару", 6000m))
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Security_headers_are_present()
    {
        var response = await _client.GetAsync("/health");

        Assert.Equal("nosniff", response.Headers.GetValues("X-Content-Type-Options").Single());
        Assert.Equal("DENY", response.Headers.GetValues("X-Frame-Options").Single());
    }

    private async Task<string> LoginAsync(string email, string password)
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest(email, password));
        response.EnsureSuccessStatusCode();

        var auth = await response.Content.ReadFromJsonAsync<AuthResponseDto>();

        return auth!.AccessToken;
    }
}
