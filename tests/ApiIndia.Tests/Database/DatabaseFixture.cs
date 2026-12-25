using ApiIndia.Api.Data;
using ApiIndia.Api.Data.Categories;
using ApiIndia.Api.Data.Context;
using ApiIndia.Api.Data.Geography;
using ApiIndia.Api.Data.Geography.Base;
using ApiIndia.Api.Data.Helplines;
using ApiIndia.Api.Data.Holidays;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Npgsql;

namespace ApiIndia.Tests.Database;

/// <summary>
/// Runs the real app against a new PostgreSQL database that is created from the migrations,
/// filled with test rows and deleted afterwards. Your own database is never read or written.
/// The server and password come from the same connection string the app uses.
/// </summary>
public class DatabaseFixture : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly string _databaseName = $"api_india_test_{Guid.NewGuid():N}";

    protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
    {
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets<Program>()
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration.GetConnectionString("ApiIndia")
            ?? throw new InvalidOperationException(
                "Database tests need the ConnectionStrings:ApiIndia user secret "
                + "or the ConnectionStrings__ApiIndia environment variable. See the README.");

        var testConnectionString = new NpgsqlConnectionStringBuilder(connectionString) { Database = _databaseName }
            .ConnectionString;

        // Replace the app's database registration, so no configuration file can point the tests elsewhere.
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<DbContextOptions<ApiIndiaDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<ApiIndiaDbContext>>();
            services.AddDbContext<ApiIndiaDbContext>(options =>
                options.UseNpgsql(testConnectionString).UseSnakeCaseNamingConvention());
        });
    }

    /// <summary>Runs one piece of work with its own DbContext.</summary>
    public async Task UseDbAsync(Func<ApiIndiaDbContext, Task> work)
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApiIndiaDbContext>();

        // Stop at once if this is ever anything but the throwaway database.
        if (db.Database.GetDbConnection().Database != _databaseName)
        {
            throw new InvalidOperationException("The tests are not connected to their own database.");
        }

        await work(db);
    }

    public async Task InitializeAsync()
    {
        await UseDbAsync(async db =>
        {
            await db.Database.MigrateAsync();
            Seed(db);
            await db.SaveChangesAsync();
        });
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await UseDbAsync(db => db.Database.EnsureDeletedAsync());
        await DisposeAsync();
    }

    private static void Seed(ApiIndiaDbContext db)
    {
        db.AddRange(
            State(27, "Maharashtra"),
            State(30, "Goa"),
            State(33, "Tamil Nadu", RecordStatus.Pending));

        db.AddRange(
            District(100, "Beta"),
            District(101, "Alpha"),
            District(102, "Pending", RecordStatus.Pending),
            District(103, "Abolished", validTo: new DateOnly(2000, 1, 1)),
            District(104, "Gamma", validTo: new DateOnly(2999, 1, 1)));

        db.AddRange(
            SubDistrict(200, "Visible"),
            SubDistrict(201, "Pending", RecordStatus.Pending),
            Village(300, "Visible"),
            Village(301, "Pending", RecordStatus.Pending));

        db.Add(new LocalBodyType { Code = "council", Name = "Council" });
        db.AddRange(City(400, "Visible"), City(401, "Pending", RecordStatus.Pending));

        db.AddRange(
            new Category { Code = "police", Name = "Police" },
            new Category { Code = "women", Name = "Women" });

        db.AddRange(
            Helpline("National police", "001", "police", null, is24x7: true),
            Helpline("National women", "002", "women", null, opens: "09:00", closes: "18:00"),
            Helpline("National pending", "003", "police", null, RecordStatus.Pending),
            Helpline("Maharashtra police", "004", "police", 27, opens: "20:00", closes: "06:00"),
            Helpline("Maharashtra women", "005", "women", 27),
            Helpline("Goa police", "006", "police", 30, opens: "18:00", closes: "00:00"));

        db.AddRange(
            Holiday("Last day of 2026", new DateOnly(2026, 12, 31), null),
            Holiday("First day of 2027", new DateOnly(2027, 1, 1), null),
            Holiday("National May", new DateOnly(2027, 5, 1), null),
            Holiday("Maharashtra May", new DateOnly(2027, 5, 1), 27, hindiName: "महाराष्ट्र विशेष", localName: "महाराष्ट्र दिन"),
            Holiday("Goa June", new DateOnly(2027, 6, 1), 30),
            Holiday("Pending July", new DateOnly(2027, 7, 1), 27, RecordStatus.Pending),
            Holiday("Last day of 2027", new DateOnly(2027, 12, 31), 27),
            Holiday("First day of 2028", new DateOnly(2028, 1, 1), null));
    }

    private static State State(int code, string name, string status = RecordStatus.Approved) => new()
    {
        Code = code, Name = name, IsUnionTerritory = false, Status = status,
        SourceUrl = "test", FetchedAt = DateTimeOffset.UnixEpoch, LastVerifiedAt = DateTimeOffset.UnixEpoch
    };

    private static District District(
        int code, string name, string status = RecordStatus.Approved, DateOnly? validTo = null) => new()
    {
        Code = code, StateCode = 27, Name = name, Status = status, ValidTo = validTo,
        SourceUrl = "test", FetchedAt = DateTimeOffset.UnixEpoch, LastVerifiedAt = DateTimeOffset.UnixEpoch
    };

    private static SubDistrict SubDistrict(int code, string name, string status = RecordStatus.Approved) => new()
    {
        Code = code, DistrictCode = 101, Name = name, Status = status,
        SourceUrl = "test", FetchedAt = DateTimeOffset.UnixEpoch, LastVerifiedAt = DateTimeOffset.UnixEpoch
    };

    private static Village Village(int code, string name, string status = RecordStatus.Approved) => new()
    {
        Code = code, SubDistrictCode = 200, Name = name, Status = status,
        SourceUrl = "test", FetchedAt = DateTimeOffset.UnixEpoch, LastVerifiedAt = DateTimeOffset.UnixEpoch
    };

    private static UrbanLocalBody City(int code, string name, string status = RecordStatus.Approved) => new()
    {
        Code = code, StateCode = 27, LocalBodyTypeCode = "council", Name = name, Status = status,
        SourceUrl = "test", FetchedAt = DateTimeOffset.UnixEpoch, LastVerifiedAt = DateTimeOffset.UnixEpoch
    };

    private static Helpline Helpline(
        string name, string number, string category, int? stateCode, string status = RecordStatus.Approved,
        bool is24x7 = false, string? opens = null, string? closes = null) => new()
    {
        Name = name, Number = number, CategoryCode = category, StateCode = stateCode,
        IsNational = stateCode == null, Is24x7 = is24x7,
        OpensAt = opens == null ? null : TimeOnly.Parse(opens), ClosesAt = closes == null ? null : TimeOnly.Parse(closes),
        IsTollFree = true, Status = status,
        SourceUrl = "test", FetchedAt = DateTimeOffset.UnixEpoch, LastVerifiedAt = DateTimeOffset.UnixEpoch
    };

    private static Holiday Holiday(
        string name, DateOnly date, int? stateCode, string status = RecordStatus.Approved,
        string hindiName = "महाराष्ट्र दिवस", string localName = "சோதனை") => new()
    {
        Name = name, Date = date, StateCode = stateCode, IsNational = stateCode == null,
        HindiName = hindiName, LocalName = localName, HolidayType = HolidayTypes.Public, Status = status,
        SourceUrl = "test", FetchedAt = DateTimeOffset.UnixEpoch, LastVerifiedAt = DateTimeOffset.UnixEpoch
    };
}

/// <summary>Test classes in this collection share one database.</summary>
[CollectionDefinition(Name)]
public class DatabaseCollection : ICollectionFixture<DatabaseFixture>
{
    public const string Name = "Database";
}
