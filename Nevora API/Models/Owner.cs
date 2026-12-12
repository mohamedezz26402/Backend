namespace Nevora_API.Models;

public class Owner
    {
        public int Owner_ID { get; set; } // PK & FK to User.User_ID
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Contact { get; set; } = string.Empty;
        public string? Company_Name { get; set; }

        // Navigation Property
        public User User { get; set; } = null!;

        // علاقات خاصة بالمالك حسب الـ ERD
        public ICollection<Property> Properties { get; set; } = new List<Property>();
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
