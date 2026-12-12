namespace Nevora_API.Models;

public class Review
{
    public int Review_ID { get; set; } // Primary Key
    public int Rating { get; set; } // مثلاً من 1 إلى 5 نجوم
    public string? Comment { get; set; }
    public DateTime Review_Date { get; set; } = DateTime.UtcNow;

    // Foreign Keys
    public int Customer_ID { get; set; }
    public Customer Customer { get; set; } = null!;

    public int Property_ID { get; set; }
    public Property Property { get; set; } = null!;
}
