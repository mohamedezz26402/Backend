namespace Nevora_API.Models;
public class Booking
{
    public int Booking_ID { get; set; } 
    public DateTime Booking_Date { get; set; } = DateTime.UtcNow;
    public DateTime Visit_Date { get; set; }
    public string Status { get; set; } = "Pending"; 
    public string? Notes { get; set; }

  
    public int Customer_ID { get; set; }
    public Customer Customer { get; set; } = null!;

    public int Property_ID { get; set; }
    public Property Property { get; set; } = null!;

    public int Owner_ID { get; set; }
    public Owner Owner { get; set; } = null!;

    
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    public ICollection<BookingManagement> BookingManagements { get; set; } = new List<BookingManagement>();
}
