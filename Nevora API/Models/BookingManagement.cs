namespace Nevora_API.Models;

public class BookingManagement
{
    public int Booking_Mgmt_ID { get; set; } 
    public string Action_Type { get; set; } = string.Empty; 
    public DateTime Action_Date { get; set; } = DateTime.UtcNow;


    public int Admin_ID { get; set; }
    public Admin Admin { get; set; } = null!;

    public int Booking_ID { get; set; }
    public Booking Booking { get; set; } = null!;
}
