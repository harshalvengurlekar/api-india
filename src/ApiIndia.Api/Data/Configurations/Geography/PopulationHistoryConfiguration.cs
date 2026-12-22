using ApiIndia.Api.Data.Configurations.Geography.Helpers;
using ApiIndia.Api.Data.Geography;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiIndia.Api.Data.Configurations.Geography;

public class PopulationHistoryConfiguration : IEntityTypeConfiguration<PopulationHistory>
{
    public void Configure(EntityTypeBuilder<PopulationHistory> builder)
    {
        builder.ToTable("population_history");

        // Each row is about exactly one place.
        builder.AddOnePlaceRules("population_history");
        builder.ToTable(t => t.HasCheckConstraint("ck_population_history_population", "population >= 0"));
        builder.ToTable(t => t.HasCheckConstraint("ck_population_history_residence", "residence IN ('total', 'rural', 'urban')"));
        builder.ToTable(t => t.HasCheckConstraint("ck_population_history_figure_type", "figure_type IN ('census', 'provisional', 'projection', 'estimate', 'derived')"));
        builder.ToTable(t => t.HasCheckConstraint("ck_population_history_census_town", "is_census_town IS NULL OR village_code IS NOT NULL"));
        builder.AddStatusRules("population_history");

        // No duplicate rows. Empty (null) columns count as equal when comparing.
        builder.HasIndex(x => new { x.StateCode, x.DistrictCode, x.SubDistrictCode, x.VillageCode, x.LocalBodyCode,
            x.ReferenceYear, x.Residence, x.FigureType, x.BoundaryYear, x.DataSource })
            .IsUnique()
            .AreNullsDistinct(false)
            .HasDatabaseName("ux_population_history_figure");
    }
}
