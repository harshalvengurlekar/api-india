using ApiIndia.Api.Contracts.Categories;
using ApiIndia.Api.Contracts.Common;

namespace ApiIndia.Api.Services.Interfaces;

public interface ICategoryService
{
    Task<PagedResponse<CategoryResponse>> GetCategoriesAsync(PageQuery paging, CancellationToken cancellationToken);

    Task<PagedResponse<CategoryResponse>> SearchCategoriesAsync(
        CategorySearchQuery query, CancellationToken cancellationToken);
}
