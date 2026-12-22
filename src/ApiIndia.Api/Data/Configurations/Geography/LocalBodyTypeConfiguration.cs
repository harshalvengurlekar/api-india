using ApiIndia.Api.Data.Geography;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiIndia.Api.Data.Configurations.Geography;

public class LocalBodyTypeConfiguration : IEntityTypeConfiguration<LocalBodyType>
{
    public void Configure(EntityTypeBuilder<LocalBodyType> builder)
    {
        builder.ToTable("local_body_types");
        builder.HasKey(x => x.Code);
    }
}
