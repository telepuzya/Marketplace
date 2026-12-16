using System.Security.Claims;
using Marketplace.Api.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Marketplace.Api.Controllers;

[ApiController]
[Route("api/auth/google")]
[EnableRateLimiting("auth")]
public class GoogleAuthController(IAuthService auth, IConfiguration configuration) : ControllerBase
{
    private const string ExternalScheme = "External";
    private const string CallbackPath = "/api/auth/google/callback";

    [HttpGet("login")]
    public IActionResult Login()
    {
        if (string.IsNullOrWhiteSpace(configuration["Authentication:Google:ClientId"]))
        {
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new { error = "Вхід через Google не налаштовано." });
        }

        return Challenge(
            new AuthenticationProperties { RedirectUri = CallbackPath },
            GoogleDefaults.AuthenticationScheme);
    }

    [HttpGet("callback")]
    public async Task<IActionResult> Callback(CancellationToken cancellationToken)
    {
        var result = await HttpContext.AuthenticateAsync(ExternalScheme);
        if (!result.Succeeded || result.Principal is null)
        {
            return Unauthorized(new { error = "Не вдалося підтвердити вхід через Google." });
        }

        var email = result.Principal.FindFirstValue(ClaimTypes.Email);
        var name = result.Principal.FindFirstValue(ClaimTypes.Name);

        await HttpContext.SignOutAsync(ExternalScheme);

        if (string.IsNullOrWhiteSpace(email))
        {
            return BadRequest(new { error = "Google не передав email." });
        }

        var response = await auth.SignInWithExternalAsync(email, name ?? email, cancellationToken);

        return Ok(response);
    }
}
