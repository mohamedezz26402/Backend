namespace Nevora_API.Models;

public class Image
    {
        public int Image_ID { get; set; } 
        public string Image_URL { get; set; } = string.Empty;
        public bool Is_Main { get; set; } = false;

      
        public int Property_ID { get; set; }
        public Property Property { get; set; } = null!;
    }
