namespace Nevora_API.Models;

public class Message
{
    public int Message_ID { get; set; }
    public string Message_Text { get; set; } = string.Empty;
    public DateTime Send_Date { get; set; } = DateTime.UtcNow;
    public bool Is_Read { get; set; } = false;

    // Foreign Keys 
    public int From_User_ID { get; set; }
    public User FromUser { get; set; } = null!;

    public int To_User_ID { get; set; }
    public User ToUser { get; set; } = null!;

    // Foreign Key 
    public int? Property_ID { get; set; }
    public Property? Property { get; set; }
}