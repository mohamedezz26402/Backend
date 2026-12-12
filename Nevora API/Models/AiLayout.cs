namespace Nevora_API.Models;


public class AiLayout
{
    public int Layout_ID { get; set; } 
    public string Layout_Name { get; set; } = string.Empty;
    public string Layout_Data { get; set; } = string.Empty; 
    public decimal Score { get; set; } 
    public DateTime Created_At { get; set; } = DateTime.UtcNow;

    public int Room_ID { get; set; }
    public Room Room { get; set; } = null!;
}
