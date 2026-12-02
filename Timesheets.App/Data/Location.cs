namespace Timesheets.App.Data;

public class Location
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;

    public List<Timesheet> Timesheets { get; set; } = new();
}
