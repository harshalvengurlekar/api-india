using ApiIndia.Api.Data.Configurations.Geography.Helpers;
using ApiIndia.Api.Data.Geography;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiIndia.Api.Data.Configurations.Geography;

public class UlbCoverageConfiguration : IEntityTypeConfiguration<UlbCoverage>
{
    public void Configure(EntityTypeBuilder<UlbCoverage> builder)
    {
        builder.ToTable("ulb_coverage");

        // Each row names exactly one covered place.
        builder.ToTable(t => t.HasCheckConstraint("ck_ulb_coverage_one_place", "num_nonnulls(district_code, sub_district_code, village_code) = 1"));
        builder.ToTable(t => t.HasCheckConstraint("ck_ulb_coverage_type", "coverage_type IN ('full', 'part')"));
        builder.ToTable(t => t.HasCheckConstraint("ck_ulb_coverage_validity", "valid_to >= valid_from"));
        builder.AddStatusRules("ulb_coverage");

        builder.AddParent(typeof(UrbanLocalBody), nameof(UlbCoverage.LocalBodyCode));
        builder.AddParent(typeof(District), nameof(UlbCoverage.DistrictCode));
        builder.AddParent(typeof(SubDistrict), nameof(UlbCoverage.SubDistrictCode));
        builder.AddParent(typeof(Village), nameof(UlbCoverage.VillageCode));

        // No duplicate rows. Empty (null) columns count as equal when comparing.
        builder.HasIndex(x => new { x.LocalBodyCode, x.DistrictCode, x.SubDistrictCode, x.VillageCode, x.ValidFrom })
            .IsUnique()
            .AreNullsDistinct(false)
            .HasDatabaseName("ux_ulb_coverage_place");
    }
}
