namespace Nevora_API.Models;

public class Report
{
    public int Report_ID { get; set; } // Primary Key
    public string Report_Type { get; set; } = string.Empty;
    public DateTime Generated_Date { get; set; } = DateTime.UtcNow;

    // Foreign Key للأدمن
    public int Admin_ID { get; set; }
    public Admin Admin { get; set; } = null!;
}
