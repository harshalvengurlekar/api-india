using Microsoft.EntityFrameworkCore;

namespace ApiIndia.Api.Data.Context;

// The class is split by area: each ApiIndiaDbContext.<Area>.cs file holds that area's tables.
public partial class ApiIndiaDbContext : DbContext
{
    public ApiIndiaDbContext(DbContextOptions<ApiIndiaDbContext> options) : base(options)
    {
    }

    // The rules for each table are in the Configurations folder, one file per table.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ConfigureGeography(modelBuilder);
        ConfigureCategories(modelBuilder);
        ConfigureHelplines(modelBuilder);
        ConfigureHolidays(modelBuilder);
        ConfigureAudit(modelBuilder);
    }
}
