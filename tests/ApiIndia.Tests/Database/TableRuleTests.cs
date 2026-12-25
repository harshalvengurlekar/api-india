using ApiIndia.Api.Data;
using ApiIndia.Api.Data.Context;
using ApiIndia.Api.Data.Geography;
using ApiIndia.Api.Data.Helplines;
using ApiIndia.Api.Data.Holidays;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace ApiIndia.Tests.Database;

/// <summary>The database itself must refuse bad rows. Every change here is rejected, so nothing is saved.</summary>
[Collection(DatabaseCollection.Name)]
public class TableRuleTests(DatabaseFixture fixture)
{
    [Fact]
    public Task A_national_helpline_cannot_have_a_state() =>
        Rejects("ck_helplines_national_or_state", db => db.Add(NewHelpline(x => x.StateCode = 27)));

    [Fact]
    public Task A_state_helpline_needs_a_state() =>
        Rejects("ck_helplines_national_or_state", db => db.Add(NewHelpline(x => x.IsNational = false)));

    [Fact]
    public Task A_24x7_helpline_cannot_have_opening_times() =>
        Rejects("ck_helplines_24x7_has_no_times", db => db.Add(NewHelpline(x =>
        {
            x.OpensAt = new TimeOnly(9, 0);
            x.ClosesAt = new TimeOnly(18, 0);
        })));

    [Fact]
    public Task Opening_and_closing_times_go_together() =>
        Rejects("ck_helplines_both_times_or_none", db => db.Add(NewHelpline(x =>
        {
            x.Is24x7 = false;
            x.OpensAt = new TimeOnly(9, 0);
        })));

    [Fact]
    public Task A_national_helpline_cannot_be_entered_twice() =>
        Rejects("ux_helplines_state_number_category", db => db.Add(NewHelpline(x => x.Number = "001")));

    [Fact]
    public Task A_helpline_needs_a_known_category() =>
        Rejects("fk_helplines_categories_category_code", db => db.Add(NewHelpline(x => x.CategoryCode = "unknown")));

    [Fact]
    public Task A_helpline_needs_a_known_status() =>
        Rejects("ck_helplines_status", db => db.Add(NewHelpline(x => x.Status = "other")));

    [Fact]
    public Task A_national_holiday_cannot_have_a_state() =>
        Rejects("ck_holidays_national_or_state", db => db.Add(NewHoliday(x => x.StateCode = 27)));

    [Fact]
    public Task A_national_holiday_cannot_be_entered_twice() =>
        Rejects("ux_holidays_state_date_name_type", db => db.Add(NewHoliday(x =>
        {
            x.Name = "National May";
            x.Date = new DateOnly(2027, 5, 1);
        })));

    [Fact]
    public Task A_holiday_needs_a_known_type() =>
        Rejects("ck_holidays_type", db => db.Add(NewHoliday(x => x.HolidayType = "other")));

    [Fact]
    public Task A_holiday_needs_a_known_state() =>
        Rejects("fk_holidays_states_state_code", db => db.Add(NewHoliday(x =>
        {
            x.IsNational = false;
            x.StateCode = 99;
        })));

    [Fact]
    public Task A_category_in_use_cannot_be_deleted() =>
        RejectsSql("fk_helplines_categories_category_code", "DELETE FROM categories WHERE code = 'police'");

    [Fact]
    public Task A_state_in_use_cannot_be_deleted() =>
        RejectsSql("fk_helplines_states_state_code", "DELETE FROM states WHERE code = 30",
            "fk_holidays_states_state_code");

    [Fact]
    public Task A_place_cannot_end_before_it_starts() =>
        RejectsSql("ck_states_validity",
            "UPDATE states SET valid_from = '2000-01-02', valid_to = '2000-01-01' WHERE code = 27");

    [Fact]
    public Task A_census_code_is_about_exactly_one_place() =>
        Rejects("ck_census_codes_one_place", db => db.Add(new CensusCode
        {
            StateCode = 27, DistrictCode = 100, CensusYear = 2011, Code = "1",
            SourceUrl = "test", FetchedAt = DateTimeOffset.UnixEpoch, LastVerifiedAt = DateTimeOffset.UnixEpoch
        }));

    private Task Rejects(string constraint, Action<ApiIndiaDbContext> change)
    {
        return fixture.UseDbAsync(async db =>
        {
            change(db);

            var error = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
            Assert.Equal(constraint, Assert.IsType<PostgresException>(error.InnerException).ConstraintName);
        });
    }

    // For changes EF would refuse on its own, before the database saw them.
    // PostgreSQL may report either constraint when a row is used by two tables.
    private Task RejectsSql(string constraint, string sql, string? orConstraint = null)
    {
        return fixture.UseDbAsync(async db =>
        {
            var error = await Assert.ThrowsAsync<PostgresException>(() => db.Database.ExecuteSqlRawAsync(sql));
            Assert.Contains(error.ConstraintName, new[] { constraint, orConstraint });
        });
    }

    // A valid row. Each test breaks one thing about it.
    private static Helpline NewHelpline(Action<Helpline> breakIt)
    {
        var helpline = new Helpline
        {
            Name = "New", Number = "999", CategoryCode = "police", IsNational = true, Is24x7 = true, IsTollFree = true,
            SourceUrl = "test", FetchedAt = DateTimeOffset.UnixEpoch, LastVerifiedAt = DateTimeOffset.UnixEpoch
        };
        breakIt(helpline);
        return helpline;
    }

    private static Holiday NewHoliday(Action<Holiday> breakIt)
    {
        var holiday = new Holiday
        {
            Name = "New", Date = new DateOnly(2027, 2, 2), HolidayType = HolidayTypes.Public, IsNational = true,
            SourceUrl = "test", FetchedAt = DateTimeOffset.UnixEpoch, LastVerifiedAt = DateTimeOffset.UnixEpoch
        };
        breakIt(holiday);
        return holiday;
    }
}
