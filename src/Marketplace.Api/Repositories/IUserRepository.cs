using Marketplace.Api.Models;

namespace Marketplace.Api.Repositories;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken);

    Task<User> AddAsync(User user, CancellationToken cancellationToken);
}
