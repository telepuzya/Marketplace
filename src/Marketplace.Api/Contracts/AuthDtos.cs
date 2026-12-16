using System.ComponentModel.DataAnnotations;

namespace Marketplace.Api.Contracts;

public sealed record RegisterRequest(
    [property: Required, EmailAddress, StringLength(256)] string Email,
    [property: Required, StringLength(100, MinimumLength = 2)] string DisplayName,
    [property: Required, StringLength(100, MinimumLength = 8)] string Password);

public sealed record LoginRequest(
    [property: Required, EmailAddress, StringLength(256)] string Email,
    [property: Required, StringLength(100)] string Password);

public sealed record AuthResponseDto(string AccessToken, DateTime ExpiresAt, string Email, string Role);
