using ApiIndia.Api.Data.Geography;
using ApiIndia.Api.Data.Geography.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ApiIndia.Api.Data.Configurations.Geography.Helpers;

/// <summary>Table rules that more than one configuration file needs.</summary>
public static class TableRules
{
    /// <summary>For states, districts, villages and every other table whose class inherits from Place.</summary>
    public static void AddPlaceRules(this EntityTypeBuilder builder, string table)
    {
        builder.ToTable(table);

        // The code is the official LGD code, so the database must not generate it.
        builder.HasKey(nameof(Place.Code));
        builder.Property(nameof(Place.Code)).ValueGeneratedNever();
        builder.Property(nameof(Place.Aliases)).HasDefaultValueSql("'{}'");

        builder.ToTable(t => t.HasCheckConstraint($"ck_{table}_validity", "valid_to >= valid_from"));
        builder.AddStatusRules(table);
    }

    /// <summary>Every record is either pending or approved, and starts as pending.</summary>
    public static void AddStatusRules(this EntityTypeBuilder builder, string table)
    {
        builder.Property(nameof(SourcedRecord.Status)).HasDefaultValue(RecordStatus.Pending);
        builder.ToTable(t => t.HasCheckConstraint($"ck_{table}_status", "status IN ('pending', 'approved')"));
    }

    /// <summary>Links a column to its parent table. A parent cannot be deleted while rows point at it.</summary>
    public static void AddParent(this EntityTypeBuilder builder, Type parent, string column)
    {
        builder.HasOne(parent).WithMany().HasForeignKey(column).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(column);
    }

    /// <summary>For tables where each row is either national or belongs to one state.</summary>
    public static void AddNationalOrStateRules(this EntityTypeBuilder builder, string table)
    {
        builder.ToTable(t => t.HasCheckConstraint(
            $"ck_{table}_national_or_state",
            "is_national = (state_code IS NULL)"));

        builder.AddParent(typeof(State), "StateCode");
    }

    /// <summary>For tables where each row is about exactly one place of any kind.</summary>
    public static void AddOnePlaceRules(this EntityTypeBuilder builder, string table)
    {
        builder.ToTable(t => t.HasCheckConstraint(
            $"ck_{table}_one_place",
            "num_nonnulls(state_code, district_code, sub_district_code, village_code, local_body_code) = 1"));

        builder.AddParent(typeof(State), nameof(PlaceFact.StateCode));
        builder.AddParent(typeof(District), nameof(PlaceFact.DistrictCode));
        builder.AddParent(typeof(SubDistrict), nameof(PlaceFact.SubDistrictCode));
        builder.AddParent(typeof(Village), nameof(PlaceFact.VillageCode));
        builder.AddParent(typeof(UrbanLocalBody), nameof(PlaceFact.LocalBodyCode));
    }
}
