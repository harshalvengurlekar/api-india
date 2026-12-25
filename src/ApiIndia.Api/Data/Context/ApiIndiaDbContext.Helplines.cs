using ApiIndia.Api.Data.Helplines;
using ApiIndia.Api.Data.Configurations.Helplines;
using Microsoft.EntityFrameworkCore;

namespace ApiIndia.Api.Data.Context;

public partial class ApiIndiaDbContext
{
    public DbSet<Helpline> Helplines { get; set; }

    private static void ConfigureHelplines(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new HelplineConfiguration());
    }
}
