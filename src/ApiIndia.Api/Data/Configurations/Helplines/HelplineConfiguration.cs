using ApiIndia.Api.Data.Categories;
using ApiIndia.Api.Data.Configurations.Geography.Helpers;
using ApiIndia.Api.Data.Helplines;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiIndia.Api.Data.Configurations.Helplines;

public class HelplineConfiguration : IEntityTypeConfiguration<Helpline>
{
    public void Configure(EntityTypeBuilder<Helpline> builder)
    {
        builder.ToTable("helplines");

        // Without this the column would be named is24x7.
        builder.Property(x => x.Is24x7).HasColumnName("is_24x7");
        builder.ToTable(t =>
        {
            t.HasCheckConstraint("ck_helplines_24x7_has_no_times", "NOT is_24x7 OR (opens_at IS NULL AND closes_at IS NULL)");
            t.HasCheckConstraint("ck_helplines_both_times_or_none", "(opens_at IS NULL) = (closes_at IS NULL)");
        });

        builder.AddNationalOrStateRules("helplines");
        builder.AddStatusRules("helplines");
        builder.AddParent(typeof(Category), nameof(Helpline.CategoryCode));

        // No duplicate rows. National rows have no state, and those empty values count as equal.
        builder.HasIndex(x => new { x.StateCode, x.Number, x.CategoryCode })
            .IsUnique()
            .AreNullsDistinct(false)
            .HasDatabaseName("ux_helplines_state_number_category");
    }
}
