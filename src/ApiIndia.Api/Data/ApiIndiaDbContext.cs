using ApiIndia.Api.Data.Audit;
using ApiIndia.Api.Data.Configurations.Audit;
using ApiIndia.Api.Data.Configurations.Geography;
using ApiIndia.Api.Data.Geography;
using Microsoft.EntityFrameworkCore;

namespace ApiIndia.Api.Data;

public class ApiIndiaDbContext : DbContext
{
    public ApiIndiaDbContext(DbContextOptions<ApiIndiaDbContext> options) : base(options)
    {
    }

    public DbSet<State> States { get; set; }
    public DbSet<District> Districts { get; set; }
    public DbSet<SubDistrict> SubDistricts { get; set; }
    public DbSet<Village> Villages { get; set; }
    public DbSet<LocalBodyType> LocalBodyTypes { get; set; }
    public DbSet<UrbanLocalBody> UrbanLocalBodies { get; set; }
    public DbSet<UlbCoverage> UlbCoverage { get; set; }
    public DbSet<PopulationHistory> PopulationHistory { get; set; }
    public DbSet<CensusCode> CensusCodes { get; set; }
    public DbSet<AuditLog> AuditLog { get; set; }

    // The rules for each table are in the Configurations folder, one file per table.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new StateConfiguration());
        modelBuilder.ApplyConfiguration(new DistrictConfiguration());
        modelBuilder.ApplyConfiguration(new SubDistrictConfiguration());
        modelBuilder.ApplyConfiguration(new VillageConfiguration());
        modelBuilder.ApplyConfiguration(new LocalBodyTypeConfiguration());
        modelBuilder.ApplyConfiguration(new UrbanLocalBodyConfiguration());
        modelBuilder.ApplyConfiguration(new UlbCoverageConfiguration());
        modelBuilder.ApplyConfiguration(new PopulationHistoryConfiguration());
        modelBuilder.ApplyConfiguration(new CensusCodeConfiguration());
        modelBuilder.ApplyConfiguration(new AuditLogConfiguration());
    }
}
