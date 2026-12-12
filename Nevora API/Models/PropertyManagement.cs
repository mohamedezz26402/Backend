namespace Nevora_API.Models;

public class PropertyManagement
{
    public int Property_Mgmt_ID { get; set; } // Primary Key
    public string Action_Type { get; set; } = string.Empty; // نوع الإجراء (Approve, Reject, Delete...)
    public DateTime Action_Date { get; set; } = DateTime.UtcNow;

    // الأدمن
    public int Admin_ID { get; set; }
    public Admin Admin { get; set; } = null!;

    // العقار
    public int Property_ID { get; set; }
    public Property Property { get; set; } = null!;
}
