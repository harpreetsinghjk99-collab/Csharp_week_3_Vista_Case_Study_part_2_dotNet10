using Microsoft.EntityFrameworkCore;
using Timesheets.App.Data;

using var db = new TimesheetsDbContext();
Console.WriteLine($"Database: {db.DbPath}");

if (!File.Exists(db.DbPath))
{
    Console.Error.WriteLine("Create the database first with dotnet ef database update --project Timesheets.App.");
    return 1;
}

var timesheets = db.Timesheets
    .OrderBy(entry => entry.Id)
    .Include(entry => entry.Staff)
    .Include(entry => entry.Client)
    .Include(entry => entry.Location)
    .ToList();

Console.WriteLine("Timesheets");
foreach (var entry in timesheets)
{
    Console.WriteLine($"{entry.Staff!.Forename} {entry.Staff.Surname} | " +
        $"{entry.Client!.CompanyName} | {entry.Location!.Name} | {entry.MinutesWorked} minutes");
}

return 0;
