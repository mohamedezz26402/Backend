namespace Nevora_API.Models;

public class Notification
{
    public int Notification_ID { get; set; } // Primary Key
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty; // نوع الإشعار
    public bool Is_Read { get; set; } = false;
    public DateTime Created_Date { get; set; } = DateTime.UtcNow;

    // Foreign Key للمستخدم
    public int User_ID { get; set; }
    public User User { get; set; } = null!;
}
