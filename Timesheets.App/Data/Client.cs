namespace Timesheets.App.Data;

public class Client
{
    public int Id { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string BillingAddress { get; set; } = string.Empty;
    public string? ContactName { get; set; }
    public string? ContactTelephone { get; set; }
    public string? ContactEmail { get; set; }

    public List<Timesheet> Timesheets { get; set; } = new();
}
