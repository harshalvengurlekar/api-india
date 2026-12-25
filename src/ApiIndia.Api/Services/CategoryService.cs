using ApiIndia.Api.Contracts.Categories;
using ApiIndia.Api.Contracts.Common;
using ApiIndia.Api.Data.Repositories.Interfaces;
using ApiIndia.Api.Services.Interfaces;

namespace ApiIndia.Api.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public Task<PagedResponse<CategoryResponse>> GetCategoriesAsync(
        PageQuery paging, CancellationToken cancellationToken)
    {
        return GetPageAsync(null, paging, cancellationToken);
    }

    public Task<PagedResponse<CategoryResponse>> SearchCategoriesAsync(
        CategorySearchQuery query, CancellationToken cancellationToken)
    {
        return GetPageAsync(query.Name, query, cancellationToken);
    }

    private async Task<PagedResponse<CategoryResponse>> GetPageAsync(
        string? name, PageQuery paging, CancellationToken cancellationToken)
    {
        var result = await _categoryRepository.GetCategoriesAsync(
            name, paging.Skip, paging.PageSize, cancellationToken);
        var categories = result.Items.Select(x => CategoryResponse.FromCategory(x)).ToList();

        return PagedResponse<CategoryResponse>.Create(categories, paging, result.Total);
    }
}
