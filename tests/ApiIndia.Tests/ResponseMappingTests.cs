using ApiIndia.Api.Contracts.Categories;
using ApiIndia.Api.Contracts.Common;
using ApiIndia.Api.Contracts.Geography;
using ApiIndia.Api.Contracts.Helplines;
using ApiIndia.Api.Contracts.Holidays;
using ApiIndia.Api.Data.Categories;
using ApiIndia.Api.Data.Geography;
using ApiIndia.Api.Data.Helplines;
using ApiIndia.Api.Data.Holidays;

namespace ApiIndia.Tests;

/// <summary>Every From method must copy every field. Records compare all fields, so one assert is enough.</summary>
public class ResponseMappingTests
{
    private static readonly DateTimeOffset Fetched = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Verified = new(2026, 2, 2, 0, 0, 0, TimeSpan.Zero);

    [Fact]
    public void State_fields_are_copied()
    {
        var actual = StateResponse.FromState(new State
        {
            Code = 1, Name = "n", LocalName = "l", Aliases = ["a"], IsUnionTerritory = true,
            SourceUrl = "s", FetchedAt = Fetched, LastVerifiedAt = Verified
        });

        Assert.Equal(new StateResponse
        {
            Code = 1, Name = "n", LocalName = "l", Aliases = ["a"], IsUnionTerritory = true,
            SourceUrl = "s", LastVerifiedAt = Verified
        }, actual);
    }

    [Fact]
    public void District_fields_are_copied()
    {
        var actual = DistrictResponse.FromDistrict(new District
        {
            Code = 1, StateCode = 2, Name = "n", LocalName = "l", Aliases = ["a"],
            SourceUrl = "s", FetchedAt = Fetched, LastVerifiedAt = Verified
        });

        Assert.Equal(new DistrictResponse
        {
            Code = 1, StateCode = 2, Name = "n", LocalName = "l", Aliases = ["a"],
            SourceUrl = "s", LastVerifiedAt = Verified
        }, actual);
    }

    [Fact]
    public void Sub_district_fields_are_copied()
    {
        var actual = SubDistrictResponse.FromSubDistrict(new SubDistrict
        {
            Code = 1, DistrictCode = 2, Name = "n", LocalName = "l", Aliases = ["a"],
            SourceUrl = "s", FetchedAt = Fetched, LastVerifiedAt = Verified
        });

        Assert.Equal(new SubDistrictResponse
        {
            Code = 1, DistrictCode = 2, Name = "n", LocalName = "l", Aliases = ["a"],
            SourceUrl = "s", LastVerifiedAt = Verified
        }, actual);
    }

    [Fact]
    public void Village_fields_are_copied()
    {
        var actual = VillageResponse.FromVillage(new Village
        {
            Code = 1, SubDistrictCode = 2, Name = "n", LocalName = "l", Aliases = ["a"],
            SourceUrl = "s", FetchedAt = Fetched, LastVerifiedAt = Verified
        });

        Assert.Equal(new VillageResponse
        {
            Code = 1, SubDistrictCode = 2, Name = "n", LocalName = "l", Aliases = ["a"],
            SourceUrl = "s", LastVerifiedAt = Verified
        }, actual);
    }

    [Fact]
    public void City_fields_are_copied()
    {
        var actual = CityResponse.FromCity(new UrbanLocalBody
        {
            Code = 1, StateCode = 2, LocalBodyTypeCode = "t", Name = "n", LocalName = "l", Aliases = ["a"],
            SourceUrl = "s", FetchedAt = Fetched, LastVerifiedAt = Verified
        });

        Assert.Equal(new CityResponse
        {
            Code = 1, StateCode = 2, Type = "t", Name = "n", LocalName = "l", Aliases = ["a"],
            SourceUrl = "s", LastVerifiedAt = Verified
        }, actual);
    }

    [Fact]
    public void Category_fields_are_copied()
    {
        var actual = CategoryResponse.FromCategory(new Category { Code = "c", Name = "n" });

        Assert.Equal(new CategoryResponse { Code = "c", Name = "n" }, actual);
    }

    [Fact]
    public void Helpline_fields_are_copied()
    {
        var actual = HelplineResponse.FromHelpline(new Helpline
        {
            Id = 1, Name = "n", Number = "1", CategoryCode = "c", Description = "d", Is24x7 = false,
            OpensAt = new TimeOnly(9, 0), ClosesAt = new TimeOnly(18, 0), IsTollFree = true, IsNational = false,
            StateCode = 27, SourceUrl = "s", FetchedAt = Fetched, LastVerifiedAt = Verified
        });

        Assert.Equal(new HelplineResponse
        {
            Id = 1, Name = "n", Number = "1", CategoryCode = "c", Description = "d", Is24x7 = false,
            OpensAt = new TimeOnly(9, 0), ClosesAt = new TimeOnly(18, 0), IsTollFree = true, IsNational = false,
            StateCode = 27, SourceUrl = "s", LastVerifiedAt = Verified
        }, actual);
    }

    [Fact]
    public void Holiday_fields_are_copied()
    {
        var actual = HolidayResponse.FromHoliday(new Holiday
        {
            Id = 1, Name = "n", HindiName = "h", LocalName = "l", Date = new DateOnly(2027, 1, 1),
            HolidayType = "public", IsNational = false, StateCode = 27,
            SourceUrl = "s", FetchedAt = Fetched, LastVerifiedAt = Verified
        });

        Assert.Equal(new HolidayResponse
        {
            Id = 1, Name = "n", HindiName = "h", LocalName = "l", Date = new DateOnly(2027, 1, 1),
            HolidayType = "public", IsNational = false, StateCode = 27,
            SourceUrl = "s", LastVerifiedAt = Verified
        }, actual);
    }

    [Theory]
    [InlineData(1, 50, 0)]
    [InlineData(3, 10, 20)]
    public void Skip_counts_the_records_before_the_page(int page, int pageSize, int expected)
    {
        Assert.Equal(expected, new PageQuery { Page = page, PageSize = pageSize }.Skip);
    }
}
