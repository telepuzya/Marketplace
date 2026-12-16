using Marketplace.Api.Models;

namespace Marketplace.Api.Security;

public interface ITokenService
{
    (string Token, DateTime ExpiresAt) CreateToken(User user);
}
