namespace Nevora_API.Models;


public class RoomFurniture
{
    public int Room_Furniture_ID { get; set; } // Primary Key
    public string Furniture_Type { get; set; } = string.Empty;
    public decimal Width { get; set; }  // بالأمتار
    public decimal Length { get; set; } // بالأمتار
    public int Quantity { get; set; } = 1;

    // Foreign Key للغرفة
    public int Room_ID { get; set; }
    public Room Room { get; set; } = null!;
}
