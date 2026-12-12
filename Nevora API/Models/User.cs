namespace Nevora_API.Models;

public class User
    {
        public int User_ID { get; set; }
        public string Full_Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public DateTime Register_Date { get; set; } = DateTime.UtcNow;

        // لنسيان كلمة المرور
        public string? Reset_Code { get; set; }
        public DateTime? Reset_Code_Expiry { get; set; }

        public Customer? Customer { get; set; }
        public Owner? Owner { get; set; }
        public Admin? Admin { get; set; }

        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
        public ICollection<Message> SentMessages { get; set; } = new List<Message>();
        public ICollection<Message> ReceivedMessages { get; set; } = new List<Message>();
        public ICollection<AiChatbot> ChatSessions { get; set; } = new List<AiChatbot>();
        public ICollection<UserManagement> UserManagementActionsReceived { get; set; } = new List<UserManagement>();
    }
