namespace Nevora_API.DTOs;

public class PropertyDetailsDto
{
    public int Property_ID { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string Property_Type { get; set; } = string.Empty;
    public string Listing_Type { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal Area { get; set; }
    public int Bedrooms { get; set; }
    public int Bathrooms { get; set; }
    public int? Year_Built { get; set; }
    public string Status { get; set; } = string.Empty;
    public int Owner_ID { get; set; }
    public List<string> Images { get; set; } = new();
}