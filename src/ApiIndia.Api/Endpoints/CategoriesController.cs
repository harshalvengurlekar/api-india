using ApiIndia.Api.Contracts.Categories;
using ApiIndia.Api.Contracts.Common;
using ApiIndia.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ApiIndia.Api.Endpoints;

[ApiController]
[Route("v1/categories")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    public CategoriesController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResponse<CategoryResponse>>> List(
        [FromQuery] PageQuery paging, CancellationToken cancellationToken)
    {
        return await _categoryService.GetCategoriesAsync(paging, cancellationToken);
    }

    [HttpGet("search")]
    public async Task<ActionResult<PagedResponse<CategoryResponse>>> Search(
        [FromQuery] CategorySearchQuery query, CancellationToken cancellationToken)
    {
        return await _categoryService.SearchCategoriesAsync(query, cancellationToken);
    }
}
