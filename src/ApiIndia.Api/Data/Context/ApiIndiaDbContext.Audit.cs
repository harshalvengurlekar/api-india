using ApiIndia.Api.Data.Audit;
using ApiIndia.Api.Data.Configurations.Audit;
using Microsoft.EntityFrameworkCore;

namespace ApiIndia.Api.Data.Context;

public partial class ApiIndiaDbContext
{
    public DbSet<AuditLog> AuditLog { get; set; }

    private static void ConfigureAudit(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new AuditLogConfiguration());
    }
}
