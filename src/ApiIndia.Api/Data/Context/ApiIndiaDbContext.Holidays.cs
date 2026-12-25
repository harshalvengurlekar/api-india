using ApiIndia.Api.Data.Holidays;
using ApiIndia.Api.Data.Configurations.Holidays;
using Microsoft.EntityFrameworkCore;

namespace ApiIndia.Api.Data.Context;

public partial class ApiIndiaDbContext
{
    public DbSet<Holiday> Holidays { get; set; }

    private static void ConfigureHolidays(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new HolidayConfiguration());
    }
}
