using ApiIndia.Api.Data.Configurations.Geography.Helpers;
using ApiIndia.Api.Data.Geography;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiIndia.Api.Data.Configurations.Geography;

public class CensusCodeConfiguration : IEntityTypeConfiguration<CensusCode>
{
    public void Configure(EntityTypeBuilder<CensusCode> builder)
    {
        builder.ToTable("census_codes");

        // Each row is about exactly one place.
        builder.AddOnePlaceRules("census_codes");
        builder.AddStatusRules("census_codes");

        // No duplicate rows. Empty (null) columns count as equal when comparing.
        builder.HasIndex(x => new { x.StateCode, x.DistrictCode, x.SubDistrictCode, x.VillageCode, x.LocalBodyCode, x.CensusYear })
            .IsUnique()
            .AreNullsDistinct(false)
            .HasDatabaseName("ux_census_codes_place_year");

        // Used when matching rows from a census file.
        builder.HasIndex(x => new { x.CensusYear, x.Code });
    }
}
