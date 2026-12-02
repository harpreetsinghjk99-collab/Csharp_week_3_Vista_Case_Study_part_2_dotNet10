using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Timesheets.App.Data;

public class TimesheetsDbContext : DbContext
{
    public DbSet<Timesheet> Timesheets { get; set; } = null!;
    public DbSet<Location> Locations { get; set; } = null!;
    public DbSet<StaffMember> Staff { get; set; } = null!;
    public DbSet<Client> Clients { get; set; } = null!;

    public string DbPath { get; }

    public TimesheetsDbContext()
    {
        var documents = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        var folder = string.IsNullOrEmpty(documents)
            ? Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData, Environment.SpecialFolderOption.Create)
            : documents;
        DbPath = Path.Combine(folder, "timesheets.net10.db");
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var connection = new SqliteConnectionStringBuilder { DataSource = DbPath, ForeignKeys = true };
        optionsBuilder.UseSqlite(connection.ToString());
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<Location>().HasData(
            new Location { Id = 1, Name = "Main Office", Address = "10 Example Street" },
            new Location { Id = 2, Name = "Training Centre", Address = "20 Example Street" });

        builder.Entity<Client>().HasData(
            new Client { Id = 1, CompanyName = "Example Retail", BillingAddress = "30 Example Street",
                ContactName = "Jordan Reed", ContactEmail = "jordan@example.com" },
            new Client { Id = 2, CompanyName = "Example Logistics", BillingAddress = "40 Example Street" });

        builder.Entity<StaffMember>().HasData(
            new StaffMember { Id = 1, Forename = "Sam", Surname = "Bennett", Email = "sam@example.com" },
            new StaffMember { Id = 2, Forename = "Morgan", Surname = "Lee", Email = "morgan@example.com" });

        builder.Entity<Timesheet>().HasData(
            new Timesheet { Id = 1, StaffId = 1, ClientId = 1, LocationId = 1, MinutesWorked = 120 },
            new Timesheet { Id = 2, StaffId = 2, ClientId = 1, LocationId = 2, MinutesWorked = 90 },
            new Timesheet { Id = 3, StaffId = 1, ClientId = 2, LocationId = 2, MinutesWorked = 60 });
    }
}
