using ApiIndia.Api.Data.Categories;
using ApiIndia.Api.Data.Configurations.Categories;
using Microsoft.EntityFrameworkCore;

namespace ApiIndia.Api.Data.Context;

public partial class ApiIndiaDbContext
{
    public DbSet<Category> Categories { get; set; }

    private static void ConfigureCategories(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new CategoryConfiguration());
    }
}
