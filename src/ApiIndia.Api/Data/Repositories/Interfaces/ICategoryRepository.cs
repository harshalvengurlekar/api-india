using ApiIndia.Api.Data.Categories;

namespace ApiIndia.Api.Data.Repositories.Interfaces;

/// <summary>Reads categories from the database.</summary>
public interface ICategoryRepository
{
    /// <summary>
    /// One page of categories whose name contains the text, or of all of them if no text is given,
    /// and the total number that matched.
    /// </summary>
    Task<(List<Category> Items, int Total)> GetCategoriesAsync(
        string? name, int skip, int take, CancellationToken cancellationToken);
}
