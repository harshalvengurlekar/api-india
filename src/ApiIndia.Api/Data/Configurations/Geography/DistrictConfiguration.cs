using ApiIndia.Api.Data.Configurations.Geography.Helpers;
using ApiIndia.Api.Data.Geography;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiIndia.Api.Data.Configurations.Geography;

public class DistrictConfiguration : IEntityTypeConfiguration<District>
{
    public void Configure(EntityTypeBuilder<District> builder)
    {
        builder.AddPlaceRules("districts");

        builder.AddParent(typeof(State), nameof(District.StateCode));
    }
}
