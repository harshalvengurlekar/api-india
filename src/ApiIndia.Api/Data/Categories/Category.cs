namespace ApiIndia.Api.Data.Categories;

/// <summary>What a record is for, such as police or ambulance. Kept general so other tables can use it.</summary>
public class Category
{
    public required string Code { get; set; }
    public required string Name { get; set; }
}
