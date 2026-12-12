using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Nevora_API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    User_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Full_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Register_Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Reset_Code = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Reset_Code_Expiry = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.User_ID);
                });

            migrationBuilder.CreateTable(
                name: "Admins",
                columns: table => new
                {
                    Admin_ID = table.Column<int>(type: "int", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Permission = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Admins", x => x.Admin_ID);
                    table.ForeignKey(
                        name: "FK_Admins_Users_Admin_ID",
                        column: x => x.Admin_ID,
                        principalTable: "Users",
                        principalColumn: "User_ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AiChatbots",
                columns: table => new
                {
                    Chat_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Session_ID = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Started_At = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Ended_At = table.Column<DateTime>(type: "datetime2", nullable: true),
                    User_ID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AiChatbots", x => x.Chat_ID);
                    table.ForeignKey(
                        name: "FK_AiChatbots_Users_User_ID",
                        column: x => x.User_ID,
                        principalTable: "Users",
                        principalColumn: "User_ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    Customer_ID = table.Column<int>(type: "int", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Profile_Pic = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.Customer_ID);
                    table.ForeignKey(
                        name: "FK_Customers_Users_Customer_ID",
                        column: x => x.Customer_ID,
                        principalTable: "Users",
                        principalColumn: "User_ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    Notification_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Is_Read = table.Column<bool>(type: "bit", nullable: false),
                    Created_Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    User_ID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.Notification_ID);
                    table.ForeignKey(
                        name: "FK_Notifications_Users_User_ID",
                        column: x => x.User_ID,
                        principalTable: "Users",
                        principalColumn: "User_ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Owners",
                columns: table => new
                {
                    Owner_ID = table.Column<int>(type: "int", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Contact = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Company_Name = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Owners", x => x.Owner_ID);
                    table.ForeignKey(
                        name: "FK_Owners_Users_Owner_ID",
                        column: x => x.Owner_ID,
                        principalTable: "Users",
                        principalColumn: "User_ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "InquiryManagements",
                columns: table => new
                {
                    Inquiry_Mgmt_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Action_Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Action_Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Admin_ID = table.Column<int>(type: "int", nullable: false),
                    Inquiry_ID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InquiryManagements", x => x.Inquiry_Mgmt_ID);
                    table.ForeignKey(
                        name: "FK_InquiryManagements_Admins_Admin_ID",
                        column: x => x.Admin_ID,
                        principalTable: "Admins",
                        principalColumn: "Admin_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Reports",
                columns: table => new
                {
                    Report_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Report_Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Generated_Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Admin_ID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reports", x => x.Report_ID);
                    table.ForeignKey(
                        name: "FK_Reports_Admins_Admin_ID",
                        column: x => x.Admin_ID,
                        principalTable: "Admins",
                        principalColumn: "Admin_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UserManagements",
                columns: table => new
                {
                    User_Mgmt_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Action_Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Action_Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Admin_ID = table.Column<int>(type: "int", nullable: false),
                    Target_User_ID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserManagements", x => x.User_Mgmt_ID);
                    table.ForeignKey(
                        name: "FK_UserManagements_Admins_Admin_ID",
                        column: x => x.Admin_ID,
                        principalTable: "Admins",
                        principalColumn: "Admin_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserManagements_Users_Target_User_ID",
                        column: x => x.Target_User_ID,
                        principalTable: "Users",
                        principalColumn: "User_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Rooms",
                columns: table => new
                {
                    Room_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Room_Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Length = table.Column<decimal>(type: "decimal(8,2)", nullable: false),
                    Width = table.Column<decimal>(type: "decimal(8,2)", nullable: false),
                    Created_At = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Customer_ID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rooms", x => x.Room_ID);
                    table.ForeignKey(
                        name: "FK_Rooms_Customers_Customer_ID",
                        column: x => x.Customer_ID,
                        principalTable: "Customers",
                        principalColumn: "Customer_ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Properties",
                columns: table => new
                {
                    Property_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Property_Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Area = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Bedrooms = table.Column<int>(type: "int", nullable: false),
                    Bathrooms = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Created_Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Owner_ID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Properties", x => x.Property_ID);
                    table.ForeignKey(
                        name: "FK_Properties_Owners_Owner_ID",
                        column: x => x.Owner_ID,
                        principalTable: "Owners",
                        principalColumn: "Owner_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AiLayouts",
                columns: table => new
                {
                    Layout_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Layout_Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Layout_Data = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Score = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    Created_At = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Room_ID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AiLayouts", x => x.Layout_ID);
                    table.ForeignKey(
                        name: "FK_AiLayouts_Rooms_Room_ID",
                        column: x => x.Room_ID,
                        principalTable: "Rooms",
                        principalColumn: "Room_ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RoomFurnitures",
                columns: table => new
                {
                    Room_Furniture_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Furniture_Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Width = table.Column<decimal>(type: "decimal(8,2)", nullable: false),
                    Length = table.Column<decimal>(type: "decimal(8,2)", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Room_ID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoomFurnitures", x => x.Room_Furniture_ID);
                    table.ForeignKey(
                        name: "FK_RoomFurnitures_Rooms_Room_ID",
                        column: x => x.Room_ID,
                        principalTable: "Rooms",
                        principalColumn: "Room_ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Bookings",
                columns: table => new
                {
                    Booking_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Booking_Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Visit_Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Customer_ID = table.Column<int>(type: "int", nullable: false),
                    Property_ID = table.Column<int>(type: "int", nullable: false),
                    Owner_ID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bookings", x => x.Booking_ID);
                    table.ForeignKey(
                        name: "FK_Bookings_Customers_Customer_ID",
                        column: x => x.Customer_ID,
                        principalTable: "Customers",
                        principalColumn: "Customer_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bookings_Owners_Owner_ID",
                        column: x => x.Owner_ID,
                        principalTable: "Owners",
                        principalColumn: "Owner_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bookings_Properties_Property_ID",
                        column: x => x.Property_ID,
                        principalTable: "Properties",
                        principalColumn: "Property_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Favorites",
                columns: table => new
                {
                    Favorite_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Date_Added = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Customer_ID = table.Column<int>(type: "int", nullable: false),
                    Property_ID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Favorites", x => x.Favorite_ID);
                    table.ForeignKey(
                        name: "FK_Favorites_Customers_Customer_ID",
                        column: x => x.Customer_ID,
                        principalTable: "Customers",
                        principalColumn: "Customer_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Favorites_Properties_Property_ID",
                        column: x => x.Property_ID,
                        principalTable: "Properties",
                        principalColumn: "Property_ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Images",
                columns: table => new
                {
                    Image_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Image_URL = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Is_Main = table.Column<bool>(type: "bit", nullable: false),
                    Property_ID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Images", x => x.Image_ID);
                    table.ForeignKey(
                        name: "FK_Images_Properties_Property_ID",
                        column: x => x.Property_ID,
                        principalTable: "Properties",
                        principalColumn: "Property_ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Messages",
                columns: table => new
                {
                    Message_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Message_Text = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Send_Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    From_User_ID = table.Column<int>(type: "int", nullable: false),
                    To_User_ID = table.Column<int>(type: "int", nullable: false),
                    Property_ID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Messages", x => x.Message_ID);
                    table.ForeignKey(
                        name: "FK_Messages_Properties_Property_ID",
                        column: x => x.Property_ID,
                        principalTable: "Properties",
                        principalColumn: "Property_ID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Messages_Users_From_User_ID",
                        column: x => x.From_User_ID,
                        principalTable: "Users",
                        principalColumn: "User_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Messages_Users_To_User_ID",
                        column: x => x.To_User_ID,
                        principalTable: "Users",
                        principalColumn: "User_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PropertyManagements",
                columns: table => new
                {
                    Property_Mgmt_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Action_Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Action_Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Admin_ID = table.Column<int>(type: "int", nullable: false),
                    Property_ID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PropertyManagements", x => x.Property_Mgmt_ID);
                    table.ForeignKey(
                        name: "FK_PropertyManagements_Admins_Admin_ID",
                        column: x => x.Admin_ID,
                        principalTable: "Admins",
                        principalColumn: "Admin_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PropertyManagements_Properties_Property_ID",
                        column: x => x.Property_ID,
                        principalTable: "Properties",
                        principalColumn: "Property_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Reviews",
                columns: table => new
                {
                    Review_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Rating = table.Column<int>(type: "int", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Review_Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Customer_ID = table.Column<int>(type: "int", nullable: false),
                    Property_ID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.Review_ID);
                    table.ForeignKey(
                        name: "FK_Reviews_Customers_Customer_ID",
                        column: x => x.Customer_ID,
                        principalTable: "Customers",
                        principalColumn: "Customer_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reviews_Properties_Property_ID",
                        column: x => x.Property_ID,
                        principalTable: "Properties",
                        principalColumn: "Property_ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BookingManagements",
                columns: table => new
                {
                    Booking_Mgmt_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Action_Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Action_Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Admin_ID = table.Column<int>(type: "int", nullable: false),
                    Booking_ID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookingManagements", x => x.Booking_Mgmt_ID);
                    table.ForeignKey(
                        name: "FK_BookingManagements_Admins_Admin_ID",
                        column: x => x.Admin_ID,
                        principalTable: "Admins",
                        principalColumn: "Admin_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BookingManagements_Bookings_Booking_ID",
                        column: x => x.Booking_ID,
                        principalTable: "Bookings",
                        principalColumn: "Booking_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Payments",
                columns: table => new
                {
                    Payment_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Payment_Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Payment_Method = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Transaction_ID = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Booking_ID = table.Column<int>(type: "int", nullable: false),
                    Customer_ID = table.Column<int>(type: "int", nullable: false),
                    Owner_ID = table.Column<int>(type: "int", nullable: false),
                    Installment_Count = table.Column<int>(type: "int", nullable: false),
                    Installment_Number = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => x.Payment_ID);
                    table.ForeignKey(
                        name: "FK_Payments_Bookings_Booking_ID",
                        column: x => x.Booking_ID,
                        principalTable: "Bookings",
                        principalColumn: "Booking_ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Payments_Customers_Customer_ID",
                        column: x => x.Customer_ID,
                        principalTable: "Customers",
                        principalColumn: "Customer_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Payments_Owners_Owner_ID",
                        column: x => x.Owner_ID,
                        principalTable: "Owners",
                        principalColumn: "Owner_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AiChatbots_Session_ID",
                table: "AiChatbots",
                column: "Session_ID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AiChatbots_User_ID",
                table: "AiChatbots",
                column: "User_ID");

            migrationBuilder.CreateIndex(
                name: "IX_AiLayouts_Room_ID",
                table: "AiLayouts",
                column: "Room_ID");

            migrationBuilder.CreateIndex(
                name: "IX_BookingManagements_Admin_ID",
                table: "BookingManagements",
                column: "Admin_ID");

            migrationBuilder.CreateIndex(
                name: "IX_BookingManagements_Booking_ID",
                table: "BookingManagements",
                column: "Booking_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_Customer_ID",
                table: "Bookings",
                column: "Customer_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_Owner_ID",
                table: "Bookings",
                column: "Owner_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_Property_ID",
                table: "Bookings",
                column: "Property_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Favorites_Customer_ID",
                table: "Favorites",
                column: "Customer_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Favorites_Property_ID",
                table: "Favorites",
                column: "Property_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Images_Property_ID",
                table: "Images",
                column: "Property_ID");

            migrationBuilder.CreateIndex(
                name: "IX_InquiryManagements_Admin_ID",
                table: "InquiryManagements",
                column: "Admin_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_From_User_ID",
                table: "Messages",
                column: "From_User_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_Property_ID",
                table: "Messages",
                column: "Property_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_To_User_ID",
                table: "Messages",
                column: "To_User_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_User_ID",
                table: "Notifications",
                column: "User_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_Booking_ID",
                table: "Payments",
                column: "Booking_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_Customer_ID",
                table: "Payments",
                column: "Customer_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_Owner_ID",
                table: "Payments",
                column: "Owner_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_Transaction_ID",
                table: "Payments",
                column: "Transaction_ID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Properties_Owner_ID",
                table: "Properties",
                column: "Owner_ID");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyManagements_Admin_ID",
                table: "PropertyManagements",
                column: "Admin_ID");

            migrationBuilder.CreateIndex(
                name: "IX_PropertyManagements_Property_ID",
                table: "PropertyManagements",
                column: "Property_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Reports_Admin_ID",
                table: "Reports",
                column: "Admin_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_Customer_ID",
                table: "Reviews",
                column: "Customer_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_Property_ID",
                table: "Reviews",
                column: "Property_ID");

            migrationBuilder.CreateIndex(
                name: "IX_RoomFurnitures_Room_ID",
                table: "RoomFurnitures",
                column: "Room_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Rooms_Customer_ID",
                table: "Rooms",
                column: "Customer_ID");

            migrationBuilder.CreateIndex(
                name: "IX_UserManagements_Admin_ID",
                table: "UserManagements",
                column: "Admin_ID");

            migrationBuilder.CreateIndex(
                name: "IX_UserManagements_Target_User_ID",
                table: "UserManagements",
                column: "Target_User_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AiChatbots");

            migrationBuilder.DropTable(
                name: "AiLayouts");

            migrationBuilder.DropTable(
                name: "BookingManagements");

            migrationBuilder.DropTable(
                name: "Favorites");

            migrationBuilder.DropTable(
                name: "Images");

            migrationBuilder.DropTable(
                name: "InquiryManagements");

            migrationBuilder.DropTable(
                name: "Messages");

            migrationBuilder.DropTable(
                name: "Notifications");

            migrationBuilder.DropTable(
                name: "Payments");

            migrationBuilder.DropTable(
                name: "PropertyManagements");

            migrationBuilder.DropTable(
                name: "Reports");

            migrationBuilder.DropTable(
                name: "Reviews");

            migrationBuilder.DropTable(
                name: "RoomFurnitures");

            migrationBuilder.DropTable(
                name: "UserManagements");

            migrationBuilder.DropTable(
                name: "Bookings");

            migrationBuilder.DropTable(
                name: "Rooms");

            migrationBuilder.DropTable(
                name: "Admins");

            migrationBuilder.DropTable(
                name: "Properties");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Owners");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
