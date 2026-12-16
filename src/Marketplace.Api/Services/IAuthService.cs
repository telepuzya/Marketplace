using Marketplace.Api.Contracts;

namespace Marketplace.Api.Services;

public interface IAuthService
{
    Task<AuthResponseDto?> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken);

    Task<AuthResponseDto?> LoginAsync(LoginRequest request, CancellationToken cancellationToken);

    Task<AuthResponseDto> SignInWithExternalAsync(string email, string displayName, CancellationToken cancellationToken);
}
