using Microsoft.EntityFrameworkCore;
using Nevora_API.Models;

namespace Nevora_API.Data;

public class NevoraDbContext : DbContext
{
    public NevoraDbContext(DbContextOptions<NevoraDbContext> options) : base(options)
    {
    }

    // 1. موديول المستخدمين والـ ISA
    public DbSet<User> Users => Set<User>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Owner> Owners => Set<Owner>();
    public DbSet<Admin> Admins => Set<Admin>();

    // 2. موديول العقارات
    public DbSet<Property> Properties => Set<Property>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();
    public DbSet<Nevora_API.Models.Image> Images => Set<Nevora_API.Models.Image>();
    public DbSet<Favorite> Favorites => Set<Favorite>();

    // 3. موديول المعاملات والمراجعات
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Review> Reviews => Set<Review>();

    // 4. موديول الشات والإشعارات والـ AI
    public DbSet<Message> Messages => Set<Message>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<AiChatbot> AiChatbots => Set<AiChatbot>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<RoomFurniture> RoomFurnitures => Set<RoomFurniture>();
    public DbSet<AiLayout> AiLayouts => Set<AiLayout>();

    // 5. موديول الإدارة والتقارير
    public DbSet<Report> Reports => Set<Report>();
    public DbSet<UserManagement> UserManagements => Set<UserManagement>();
    public DbSet<PropertyManagement> PropertyManagements => Set<PropertyManagement>();
    public DbSet<BookingManagement> BookingManagements => Set<BookingManagement>();
    public DbSet<InquiryManagement> InquiryManagements => Set<InquiryManagement>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 1. ISA Relationships (1-to-1)
        modelBuilder.Entity<Customer>()
            .HasKey(c => c.Customer_ID);
        modelBuilder.Entity<Customer>()
            .HasOne(c => c.User)
            .WithOne(u => u.Customer)
            .HasForeignKey<Customer>(c => c.Customer_ID)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Owner>()
            .HasKey(o => o.Owner_ID);
        modelBuilder.Entity<Owner>()
            .HasOne(o => o.User)
            .WithOne(u => u.Owner)
            .HasForeignKey<Owner>(o => o.Owner_ID)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Admin>()
            .HasKey(a => a.Admin_ID);
        modelBuilder.Entity<Admin>()
            .HasOne(a => a.User)
            .WithOne(u => u.Admin)
            .HasForeignKey<Admin>(a => a.Admin_ID)
            .OnDelete(DeleteBehavior.Cascade);

        // 2. Primary Keys
        modelBuilder.Entity<User>().HasKey(u => u.User_ID);
        modelBuilder.Entity<Property>().HasKey(p => p.Property_ID);
        modelBuilder.Entity<Nevora_API.Models.Image>().HasKey(i => i.Image_ID);
        modelBuilder.Entity<Favorite>().HasKey(f => f.Favorite_ID);
        modelBuilder.Entity<Booking>().HasKey(b => b.Booking_ID);
        modelBuilder.Entity<Payment>().HasKey(p => p.Payment_ID);
        modelBuilder.Entity<Review>().HasKey(r => r.Review_ID);
        modelBuilder.Entity<Message>().HasKey(m => m.Message_ID);
        modelBuilder.Entity<Notification>().HasKey(n => n.Notification_ID);
        modelBuilder.Entity<AiChatbot>().HasKey(c => c.Chat_ID);
        modelBuilder.Entity<Room>().HasKey(r => r.Room_ID);
        modelBuilder.Entity<RoomFurniture>().HasKey(rf => rf.Room_Furniture_ID);
        modelBuilder.Entity<AiLayout>().HasKey(l => l.Layout_ID);
        modelBuilder.Entity<Report>().HasKey(r => r.Report_ID);
        modelBuilder.Entity<UserManagement>().HasKey(um => um.User_Mgmt_ID);
        modelBuilder.Entity<PropertyManagement>().HasKey(pm => pm.Property_Mgmt_ID);
        modelBuilder.Entity<BookingManagement>().HasKey(bm => bm.Booking_Mgmt_ID);
        modelBuilder.Entity<InquiryManagement>().HasKey(im => im.Inquiry_Mgmt_ID);
        modelBuilder.Entity<ContactMessage>().HasKey(cm => cm.ContactMessage_ID);

        // 3. Unique Constraints
        modelBuilder.Entity<Payment>()
            .HasIndex(p => p.Transaction_ID)
            .IsUnique();

        modelBuilder.Entity<AiChatbot>()
            .HasIndex(c => c.Session_ID)
            .IsUnique();

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // 4. Relationships
        modelBuilder.Entity<Message>()
            .HasOne(m => m.FromUser)
            .WithMany(u => u.SentMessages)
            .HasForeignKey(m => m.From_User_ID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Message>()
            .HasOne(m => m.ToUser)
            .WithMany(u => u.ReceivedMessages)
            .HasForeignKey(m => m.To_User_ID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Message>()
            .HasOne(m => m.Property)
            .WithMany(p => p.Messages)
            .HasForeignKey(m => m.Property_ID)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Booking>()
            .HasOne(b => b.Customer)
            .WithMany(c => c.Bookings)
            .HasForeignKey(b => b.Customer_ID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Booking>()
            .HasOne(b => b.Owner)
            .WithMany(o => o.Bookings)
            .HasForeignKey(b => b.Owner_ID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Booking>()
            .HasOne(b => b.Property)
            .WithMany(p => p.Bookings)
            .HasForeignKey(b => b.Property_ID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Payment>()
            .HasOne(p => p.Booking)
            .WithMany(b => b.Payments)
            .HasForeignKey(p => p.Booking_ID)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Payment>()
            .HasOne(p => p.Customer)
            .WithMany(c => c.Payments)
            .HasForeignKey(p => p.Customer_ID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Payment>()
            .HasOne(p => p.Owner)
            .WithMany(o => o.Payments)
            .HasForeignKey(p => p.Owner_ID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Payment>()
            .HasOne(p => p.Property)
            .WithMany()
            .HasForeignKey(p => p.Property_ID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Favorite>()
            .HasOne(f => f.Customer)
            .WithMany(c => c.Favorites)
            .HasForeignKey(f => f.Customer_ID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Review>()
            .HasOne(r => r.Customer)
            .WithMany(c => c.Reviews)
            .HasForeignKey(r => r.Customer_ID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<UserManagement>()
            .HasOne(um => um.Admin)
            .WithMany(a => a.UserManagements)
            .HasForeignKey(um => um.Admin_ID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<UserManagement>()
            .HasOne(um => um.TargetUser)
            .WithMany(u => u.UserManagementActionsReceived)
            .HasForeignKey(um => um.Target_User_ID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<PropertyManagement>()
            .HasOne(pm => pm.Admin)
            .WithMany(a => a.PropertyManagements)
            .HasForeignKey(pm => pm.Admin_ID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<BookingManagement>()
            .HasOne(bm => bm.Admin)
            .WithMany(a => a.BookingManagements)
            .HasForeignKey(bm => bm.Admin_ID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<InquiryManagement>()
            .HasOne(im => im.Admin)
            .WithMany(a => a.InquiryManagements)
            .HasForeignKey(im => im.Admin_ID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<AiChatbot>()
            .HasOne(c => c.User)
            .WithMany(u => u.ChatSessions)
            .HasForeignKey(c => c.User_ID)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Property>()
            .HasOne(p => p.Owner)
            .WithMany(o => o.Properties)
            .HasForeignKey(p => p.Owner_ID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Nevora_API.Models.Image>()
            .HasOne(i => i.Property)
            .WithMany(p => p.Images)
            .HasForeignKey(i => i.Property_ID)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Favorite>()
            .HasOne(f => f.Property)
            .WithMany(p => p.Favorites)
            .HasForeignKey(f => f.Property_ID)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Review>()
            .HasOne(r => r.Property)
            .WithMany(p => p.Reviews)
            .HasForeignKey(r => r.Property_ID)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PropertyManagement>()
            .HasOne(pm => pm.Property)
            .WithMany(p => p.PropertyManagements)
            .HasForeignKey(pm => pm.Property_ID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<BookingManagement>()
            .HasOne(bm => bm.Booking)
            .WithMany(b => b.BookingManagements)
            .HasForeignKey(bm => bm.Booking_ID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Notification>()
            .HasOne(n => n.User)
            .WithMany(u => u.Notifications)
            .HasForeignKey(n => n.User_ID)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Report>()
            .HasOne(r => r.Admin)
            .WithMany(a => a.Reports)
            .HasForeignKey(r => r.Admin_ID)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Room>()
            .HasOne(r => r.Customer)
            .WithMany(c => c.Rooms)
            .HasForeignKey(r => r.Customer_ID)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<RoomFurniture>()
            .HasOne(rf => rf.Room)
            .WithMany(r => r.RoomFurnitures)
            .HasForeignKey(rf => rf.Room_ID)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<AiLayout>()
            .HasOne(l => l.Room)
            .WithMany(r => r.AiLayouts)
            .HasForeignKey(l => l.Room_ID)
            .OnDelete(DeleteBehavior.Cascade);

        // 5. Decimal Precision
        modelBuilder.Entity<Property>().Property(p => p.Price).HasColumnType("decimal(18,2)");
        modelBuilder.Entity<Property>().Property(p => p.Area).HasColumnType("decimal(10,2)");
        modelBuilder.Entity<Payment>().Property(p => p.Amount).HasColumnType("decimal(18,2)");
        modelBuilder.Entity<Room>().Property(r => r.Length).HasColumnType("decimal(8,2)");
        modelBuilder.Entity<Room>().Property(r => r.Width).HasColumnType("decimal(8,2)");
        modelBuilder.Entity<RoomFurniture>().Property(rf => rf.Length).HasColumnType("decimal(8,2)");
        modelBuilder.Entity<RoomFurniture>().Property(rf => rf.Width).HasColumnType("decimal(8,2)");
        modelBuilder.Entity<AiLayout>().Property(l => l.Score).HasColumnType("decimal(5,2)");
    }
}
