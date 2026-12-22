using ApiIndia.Api.Data.Configurations.Geography.Helpers;
using ApiIndia.Api.Data.Geography;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiIndia.Api.Data.Configurations.Geography;

public class UrbanLocalBodyConfiguration : IEntityTypeConfiguration<UrbanLocalBody>
{
    public void Configure(EntityTypeBuilder<UrbanLocalBody> builder)
    {
        builder.AddPlaceRules("urban_local_bodies");

        builder.AddParent(typeof(State), nameof(UrbanLocalBody.StateCode));

        builder.AddParent(typeof(LocalBodyType), nameof(UrbanLocalBody.LocalBodyTypeCode));
    }
}
