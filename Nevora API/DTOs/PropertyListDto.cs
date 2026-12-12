namespace Nevora_API.DTOs;

public class PropertyListDto
{
    public int Property_ID { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string Property_Type { get; set; } = string.Empty;
    public string Listing_Type { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal Area { get; set; }
    public int Bedrooms { get; set; }
    public int Bathrooms { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Main_Image_URL { get; set; }
}