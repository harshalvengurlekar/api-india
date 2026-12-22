using ApiIndia.Api.Data.Configurations.Geography.Helpers;
using ApiIndia.Api.Data.Geography;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiIndia.Api.Data.Configurations.Geography;

public class VillageConfiguration : IEntityTypeConfiguration<Village>
{
    public void Configure(EntityTypeBuilder<Village> builder)
    {
        builder.AddPlaceRules("villages");

        builder.AddParent(typeof(SubDistrict), nameof(Village.SubDistrictCode));
    }
}
