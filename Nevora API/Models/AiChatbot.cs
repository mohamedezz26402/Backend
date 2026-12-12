namespace Nevora_API.Models;

public class AiChatbot
{
    public int Chat_ID { get; set; }
    public string Session_ID { get; set; } = string.Empty;
    public DateTime Started_At { get; set; } = DateTime.UtcNow;
    public DateTime? Ended_At { get; set; }

    public int User_ID { get; set; }
    public User User { get; set; } = null!;
}