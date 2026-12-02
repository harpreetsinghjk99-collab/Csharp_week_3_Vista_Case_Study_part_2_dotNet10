namespace Timesheets.App.Data;

public class Timesheet
{
    public int Id { get; set; }
    public int MinutesWorked { get; set; }

    public int StaffId { get; set; }
    public StaffMember? Staff { get; set; }
    public int ClientId { get; set; }
    public Client? Client { get; set; }
    public int LocationId { get; set; }
    public Location? Location { get; set; }
}
