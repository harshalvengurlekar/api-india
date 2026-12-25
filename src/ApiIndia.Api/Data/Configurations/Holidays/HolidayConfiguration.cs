using ApiIndia.Api.Data.Configurations.Geography.Helpers;
using ApiIndia.Api.Data.Holidays;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiIndia.Api.Data.Configurations.Holidays;

public class HolidayConfiguration : IEntityTypeConfiguration<Holiday>
{
    public void Configure(EntityTypeBuilder<Holiday> builder)
    {
        builder.ToTable("holidays");

        builder.AddNationalOrStateRules("holidays");
        builder.AddStatusRules("holidays");
        builder.ToTable(t => t.HasCheckConstraint(
            "ck_holidays_type",
            "holiday_type IN ('gazetted', 'restricted', 'public', 'bank')"));

        // No duplicate rows. National rows have no state, and those empty values count as equal.
        builder.HasIndex(x => new { x.StateCode, x.Date, x.Name, x.HolidayType })
            .IsUnique()
            .AreNullsDistinct(false)
            .HasDatabaseName("ux_holidays_state_date_name_type");
    }
}
