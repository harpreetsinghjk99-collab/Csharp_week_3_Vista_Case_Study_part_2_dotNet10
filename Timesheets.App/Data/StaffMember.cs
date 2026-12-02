namespace Timesheets.App.Data;

public class StaffMember
{
    public int Id { get; set; }
    public string Surname { get; set; } = string.Empty;
    public string Forename { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    public List<Timesheet> Timesheets { get; set; } = new();
}
