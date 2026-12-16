using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Marketplace.Api.Contracts;
using Xunit;

namespace Marketplace.Api.Tests;

public class AuthTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Register_creates_buyer_and_returns_token()
    {
        var email = $"buyer-{Guid.NewGuid():N}@example.com";

        var response = await _client.PostAsJsonAsync("/api/auth/register",
            new RegisterRequest(email, "Тестовий покупець", "Password123!"));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var auth = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
        Assert.NotNull(auth);
        Assert.False(string.IsNullOrWhiteSpace(auth!.AccessToken));
        Assert.Equal("Buyer", auth.Role);
    }

    [Fact]
    public async Task Login_with_wrong_password_returns_unauthorized()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login",
            new LoginRequest("seller@example.com", "wrong-password"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Creating_listing_without_token_returns_unauthorized()
    {
        var response = await _client.PostAsJsonAsync("/api/listings", SampleListing());

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Buyer_cannot_create_listing()
    {
        var token = await LoginAsync("buyer@example.com", "Password123!");
        var response = await SendWithTokenAsync(HttpMethod.Post, "/api/listings", SampleListing(), token);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Seller_can_create_listing()
    {
        var token = await LoginAsync("seller@example.com", "Password123!");
        var response = await SendWithTokenAsync(HttpMethod.Post, "/api/listings", SampleListing(), token);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var listing = await response.Content.ReadFromJsonAsync<ListingDto>();
        Assert.Equal("Draft", listing!.Status);
    }

    private async Task<string> LoginAsync(string email, string password)
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest(email, password));
        response.EnsureSuccessStatusCode();

        var auth = await response.Content.ReadFromJsonAsync<AuthResponseDto>();

        return auth!.AccessToken;
    }

    private async Task<HttpResponseMessage> SendWithTokenAsync(HttpMethod method, string url, object body, string token)
    {
        using var request = new HttpRequestMessage(method, url) { Content = JsonContent.Create(body) };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        return await _client.SendAsync(request);
    }

    private static CreateListingRequest SampleListing() =>
        new("Тестовий товар", "Опис тестового товару для перевірки", 100m, 1);
}
