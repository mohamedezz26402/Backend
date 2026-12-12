namespace Nevora_API.Models;

public class Property
{
    public int Property_ID { get; set; } // Primary Key
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Property_Type { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal Area { get; set; }
    public string Location { get; set; } = string.Empty;
    public int Bedrooms { get; set; }
    public int Bathrooms { get; set; }
    public string Status { get; set; } = "Available"; // (Available/Booked/Unavailable)
    public string Listing_Type { get; set; } = "Sale"; // (Sale/Rent)
    public int? Year_Built { get; set; }
    public DateTime Created_Date { get; set; } = DateTime.UtcNow;

    // Foreign Key للمالك
    public int Owner_ID { get; set; }
    public Owner Owner { get; set; } = null!;

    // Navigation Properties
    public ICollection<Image> Images { get; set; } = new List<Image>();
    public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
    public ICollection<Message> Messages { get; set; } = new List<Message>();
    public ICollection<PropertyManagement> PropertyManagements { get; set; } = new List<PropertyManagement>();
}