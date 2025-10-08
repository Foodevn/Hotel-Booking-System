using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class SeedAndFixAllTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Rooms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoomNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rooms", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Bookings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    RoomId = table.Column<int>(type: "int", nullable: false),
                    CheckInDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CheckOutDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bookings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Bookings_Rooms_RoomId",
                        column: x => x.RoomId,
                        principalTable: "Rooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Bookings_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Payments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Method = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PaymentStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BookingId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Payments_Bookings_BookingId",
                        column: x => x.BookingId,
                        principalTable: "Bookings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Rooms",
                columns: new[] { "Id", "Price", "RoomNumber", "Status", "Type" },
                values: new object[,]
                {
                    { 1, 500000m, "101", "Available", "Single" },
                    { 2, 800000m, "102", "Available", "Double" },
                    { 3, 1500000m, "201", "Available", "Suite" },
                    { 4, 1200000m, "202", "Available", "Deluxe" },
                    { 5, 3000000m, "301", "Available", "Presidential" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Email", "Name", "Password", "Role" },
                values: new object[,]
                {
                    { 1, "admin@hotel.com", "admin", "Admin@123", "Admin" },
                    { 2, "john@gmail.com", "john_doe", "User@123", "Customer" },
                    { 3, "jane@gmail.com", "jane_smith", "User@123", "Customer" },
                    { 4, "bob@gmail.com", "bob_wilson", "User@123", "Customer" },
                    { 5, "alice@gmail.com", "alice_brown", "User@123", "Customer" }
                });

            migrationBuilder.InsertData(
                table: "Bookings",
                columns: new[] { "Id", "CheckInDate", "CheckOutDate", "RoomId", "Status", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 10, 12, 16, 20, 10, 404, DateTimeKind.Local).AddTicks(171), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "Confirmed", 2 },
                    { 2, new DateTime(2025, 10, 17, 16, 20, 10, 405, DateTimeKind.Local).AddTicks(1216), new DateTime(2025, 2, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "Confirmed", 3 },
                    { 3, new DateTime(2025, 10, 2, 16, 20, 10, 405, DateTimeKind.Local).AddTicks(1229), new DateTime(2025, 3, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "Completed", 4 },
                    { 4, new DateTime(2025, 10, 22, 16, 20, 10, 405, DateTimeKind.Local).AddTicks(1231), new DateTime(2025, 4, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, "Pending", 5 },
                    { 5, new DateTime(2025, 9, 22, 16, 20, 10, 405, DateTimeKind.Local).AddTicks(1233), new DateTime(2025, 5, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, "Completed", 2 }
                });

            migrationBuilder.InsertData(
                table: "Payments",
                columns: new[] { "Id", "Amount", "BookingId", "Method", "PaymentStatus" },
                values: new object[,]
                {
                    { 1, 1000000m, 1, "Credit Card", "Paid" },
                    { 2, 2400000m, 2, "Bank Transfer", "Paid" },
                    { 3, 4500000m, 3, "Cash", "Paid" },
                    { 4, 3600000m, 4, "Credit Card", "Pending" },
                    { 5, 6000000m, 5, "Bank Transfer", "Paid" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_RoomId",
                table: "Bookings",
                column: "RoomId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_UserId",
                table: "Bookings",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_BookingId",
                table: "Payments",
                column: "BookingId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Payments");

            migrationBuilder.DropTable(
                name: "Bookings");

            migrationBuilder.DropTable(
                name: "Rooms");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
