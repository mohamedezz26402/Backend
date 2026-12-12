namespace Nevora_API.Models;

public class Room
{
    public int Room_ID { get; set; } // Primary Key
    public string Room_Type { get; set; } = string.Empty; // (Bedroom/LivingRoom/Office/Other)
    public decimal Length { get; set; } // بالأمتار
    public decimal Width { get; set; }  // بالأمتار
    public DateTime Created_At { get; set; } = DateTime.UtcNow;

    // Foreign Key للعميل
    public int Customer_ID { get; set; }
    public Customer Customer { get; set; } = null!;

    // Navigation Properties
    public ICollection<RoomFurniture> RoomFurnitures { get; set; } = new List<RoomFurniture>();
    public ICollection<AiLayout> AiLayouts { get; set; } = new List<AiLayout>();
}
