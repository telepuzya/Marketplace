using Marketplace.Api.Contracts;
using Marketplace.Api.Models;
using Marketplace.Api.Repositories;
using Marketplace.Api.Security;

namespace Marketplace.Api.Services;

public class AuthService(IUserRepository users, IPasswordHasher hasher, ITokenService tokens) : IAuthService
{
    public async Task<AuthResponseDto?> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        if (await users.GetByEmailAsync(email, cancellationToken) is not null)
        {
            return null;
        }

        var user = await users.AddAsync(
            new User
            {
                Email = email,
                DisplayName = request.DisplayName.Trim(),
                PasswordHash = hasher.Hash(request.Password),
                Role = UserRole.Buyer,
                CreatedAt = DateTime.UtcNow
            },
            cancellationToken);

        return Issue(user);
    }

    public async Task<AuthResponseDto?> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var user = await users.GetByEmailAsync(request.Email.Trim().ToLowerInvariant(), cancellationToken);

        if (user is null || !hasher.Verify(request.Password, user.PasswordHash))
        {
            return null;
        }

        return Issue(user);
    }

    private AuthResponseDto Issue(User user)
    {
        var (token, expiresAt) = tokens.CreateToken(user);

        return new AuthResponseDto(token, expiresAt, user.Email, user.Role.ToString());
    }

    public async Task<AuthResponseDto> SignInWithExternalAsync(
        string email,
        string displayName,
        CancellationToken cancellationToken)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();
        var user = await users.GetByEmailAsync(normalizedEmail, cancellationToken)
            ?? await users.AddAsync(
                new User
                {
                    Email = normalizedEmail,
                    DisplayName = displayName.Trim()[..Math.Min(displayName.Trim().Length, 100)],
                    PasswordHash = string.Empty,
                    Role = UserRole.Buyer,
                    CreatedAt = DateTime.UtcNow
                },
                cancellationToken);

        return Issue(user);
    }
}
