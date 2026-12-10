using Marketplace.Api.Contracts;
using Marketplace.Api.Repositories;

namespace Marketplace.Api.Services;

public class CategoryService(ICategoryRepository categories) : ICategoryService
{
    public async Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        var items = await categories.GetAllAsync(cancellationToken);

        return items
            .Select(category => new CategoryDto(category.Id, category.Name, category.Slug))
            .ToList();
    }
}
