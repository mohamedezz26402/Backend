namespace Nevora_API.Models; 
 public class Favorite
    {
        public int Favorite_ID { get; set; }
        public DateTime Date_Added { get; set; } = DateTime.UtcNow;

        
        public int Customer_ID { get; set; }
        public Customer Customer { get; set; } = null!;

        public int Property_ID { get; set; }
        public Property Property { get; set; } = null!;
    }
