namespace Nevora_API.Models; 

public class Admin
{
    public int Admin_ID { get; set; } 
    public string Role { get; set; } = string.Empty;
    public string Permission { get; set; } = string.Empty;

    public User User { get; set; } = null!;

    public ICollection<Report> Reports { get; set; } = new List<Report>();
    public ICollection<UserManagement> UserManagements { get; set; } = new List<UserManagement>();
    public ICollection<PropertyManagement> PropertyManagements { get; set; } = new List<PropertyManagement>();
    public ICollection<BookingManagement> BookingManagements { get; set; } = new List<BookingManagement>();
    public ICollection<InquiryManagement> InquiryManagements { get; set; } = new List<InquiryManagement>();
}