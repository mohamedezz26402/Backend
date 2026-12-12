namespace Nevora_API.Models; 

    public class Customer
    {
        public int Customer_ID { get; set; } 
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string? Profile_Pic { get; set; }

        
        public User User { get; set; } = null!;

        
        public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
        public ICollection<Room> Rooms { get; set; } = new List<Room>();
    }
