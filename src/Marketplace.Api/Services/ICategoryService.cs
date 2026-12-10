using Marketplace.Api.Contracts;

namespace Marketplace.Api.Services;

public interface ICategoryService
{
    Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken cancellationToken);
}
