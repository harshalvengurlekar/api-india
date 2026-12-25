using ApiIndia.Api.Data.Configurations.Geography;
using ApiIndia.Api.Data.Geography;
using Microsoft.EntityFrameworkCore;

namespace ApiIndia.Api.Data.Context;

public partial class ApiIndiaDbContext
{
    public DbSet<State> States { get; set; }
    public DbSet<District> Districts { get; set; }
    public DbSet<SubDistrict> SubDistricts { get; set; }
    public DbSet<Village> Villages { get; set; }
    public DbSet<LocalBodyType> LocalBodyTypes { get; set; }
    public DbSet<UrbanLocalBody> UrbanLocalBodies { get; set; }
    public DbSet<UlbCoverage> UlbCoverage { get; set; }
    public DbSet<PopulationHistory> PopulationHistory { get; set; }
    public DbSet<CensusCode> CensusCodes { get; set; }

    private static void ConfigureGeography(ModelBuilder modelBuilder)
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
    }
}
