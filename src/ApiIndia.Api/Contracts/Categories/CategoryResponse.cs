using ApiIndia.Api.Data.Categories;

namespace ApiIndia.Api.Contracts.Categories;

public sealed record CategoryResponse
{
    public required string Code { get; set; }
    public required string Name { get; set; }

    public static CategoryResponse FromCategory(Category category)
    {
        return new()
        {
            Code = category.Code,
            Name = category.Name
        };
    }
}
