using System.Net;
using System.Net.Http.Json;
using Marketplace.Api.Contracts;
using Xunit;

namespace Marketplace.Api.Tests;

public class RateLimitTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Repeated_login_attempts_are_throttled()
    {
        HttpStatusCode? last = null;

        for (var attempt = 0; attempt < 12; attempt++)
        {
            var response = await _client.PostAsJsonAsync(
                "/api/auth/login",
                new LoginRequest("seller@example.com", "wrong-password"));
            last = response.StatusCode;
        }

        Assert.Equal(HttpStatusCode.TooManyRequests, last);
    }
}
