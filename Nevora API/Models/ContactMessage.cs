namespace Nevora_API.Models;

public class ContactMessage
{
    public int ContactMessage_ID { get; set; } // Primary Key
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime Created_Date { get; set; } = DateTime.UtcNow;
}