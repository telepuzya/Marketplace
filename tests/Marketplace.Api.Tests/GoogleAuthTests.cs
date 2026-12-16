using System.Net;
using Xunit;

namespace Marketplace.Api.Tests;

public class GoogleAuthTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient(new Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactoryClientOptions
    {
        AllowAutoRedirect = false
    });

    [Fact]
    public async Task Google_login_without_configuration_returns_service_unavailable()
    {
        var response = await _client.GetAsync("/api/auth/google/login");

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
    }

    [Fact]
    public async Task Google_callback_without_external_session_returns_unauthorized()
    {
        var response = await _client.GetAsync("/api/auth/google/callback");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
