namespace Nevora_API.Models;

public class Payment
{
    public int Payment_ID { get; set; } // Primary Key
    public decimal Amount { get; set; }
    public DateTime Payment_Date { get; set; } = DateTime.UtcNow;
    public string Payment_Method { get; set; } = string.Empty;
    public string Status { get; set; } = "Pending"; // (Pending/Completed/Failed/Refunded)
    public string Transaction_ID { get; set; } = string.Empty; // Unique Constraint

    // Foreign Keys
    public int Property_ID { get; set; }
    public Property Property { get; set; } = null!;

    public int? Booking_ID { get; set; }
    public Booking? Booking { get; set; }

    public int Customer_ID { get; set; }
    public Customer Customer { get; set; } = null!;

    public int Owner_ID { get; set; }
    public Owner Owner { get; set; } = null!;

    public int Installment_Count { get; set; } = 1;
    public int Installment_Number { get; set; } = 1;
}