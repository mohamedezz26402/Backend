namespace Nevora_API.Models;


public class InquiryManagement
{
    public int Inquiry_Mgmt_ID { get; set; } 
    public string Action_Type { get; set; } = string.Empty; 
    public DateTime Action_Date { get; set; } = DateTime.UtcNow;

    public int Admin_ID { get; set; }
    public Admin Admin { get; set; } = null!;

    public int Inquiry_ID { get; set; }
}
