namespace Nevora_API.Models;

public class UserManagement
{
    public int User_Mgmt_ID { get; set; } // Primary Key
    public string Action_Type { get; set; } = string.Empty; // نوع الإجراء (Block, Activate, Update...)
    public DateTime Action_Date { get; set; } = DateTime.UtcNow;

    // الأدمن اللي نفذ الإجراء
    public int Admin_ID { get; set; }
    public Admin Admin { get; set; } = null!;

    // المستخدم المستهدف بالإجراء
    public int Target_User_ID { get; set; }
    public User TargetUser { get; set; } = null!;
}
