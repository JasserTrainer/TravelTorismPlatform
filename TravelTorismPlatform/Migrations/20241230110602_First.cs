using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TravelTorismPlatform.Migrations
{
    public partial class First : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Image = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PaymentMethods",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VisaNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ExpireDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Balance = table.Column<float>(type: "real", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentMethods", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Image = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CountryCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Nationality = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Trips",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Image = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Price = table.Column<float>(type: "real", nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trips", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Trips_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Region = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TotalPrice = table.Column<float>(type: "real", nullable: true),
                    TripDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CompletDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    IsApproved = table.Column<bool>(type: "bit", nullable: true),
                    IsComplete = table.Column<bool>(type: "bit", nullable: true),
                    IsPaid = table.Column<bool>(type: "bit", nullable: true),
                    IsCheckedOut = table.Column<bool>(type: "bit", nullable: true),
                    PaymentMethodId = table.Column<int>(type: "int", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_PaymentMethods_PaymentMethodId",
                        column: x => x.PaymentMethodId,
                        principalTable: "PaymentMethods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Orders_Users_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Testimoials",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Testimoials", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Testimoials_Users_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrderTrips",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    TripId = table.Column<int>(type: "int", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Units = table.Column<int>(type: "int", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderTrips", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderTrips_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderTrips_Trips_TripId",
                        column: x => x.TripId,
                        principalTable: "Trips",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "CreationDate", "Description", "Image", "Name", "UpdateDate" },
                values: new object[,]
                {
                    { 1, new DateTime(2024, 12, 30, 11, 6, 1, 892, DateTimeKind.Utc).AddTicks(5353), "Explore archaeological sites and historical landmarks.", "historical_tours.jpg", "Historical Tours", null },
                    { 2, new DateTime(2024, 12, 30, 11, 6, 1, 892, DateTimeKind.Utc).AddTicks(5355), "Enjoy fun activities at parks and entertainment venues.", "recreational_tours.jpg", "Recreational Tours", null },
                    { 3, new DateTime(2024, 12, 30, 11, 6, 1, 892, DateTimeKind.Utc).AddTicks(5357), "Discover islands and beaches through sea cruises.", "cruise_tours.jpg", "Cruise Tours", null },
                    { 4, new DateTime(2024, 12, 30, 11, 6, 1, 892, DateTimeKind.Utc).AddTicks(5358), "Engage in adventurous activities like mountain climbing and cycling.", "adventure_programs.jpg", "Adventure Programs", null }
                });

            migrationBuilder.InsertData(
                table: "PaymentMethods",
                columns: new[] { "Id", "Balance", "Code", "CreationDate", "ExpireDate", "UpdateDate", "VisaNumber" },
                values: new object[,]
                {
                    { 1, 5000f, "123", new DateTime(2024, 12, 30, 11, 6, 1, 892, DateTimeKind.Utc).AddTicks(5440), new DateTime(2025, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "4111111111111111" },
                    { 2, 3000f, "456", new DateTime(2024, 12, 30, 11, 6, 1, 892, DateTimeKind.Utc).AddTicks(5442), new DateTime(2026, 6, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "5555555555554444" },
                    { 3, 10500f, "789", new DateTime(2024, 12, 30, 11, 6, 1, 892, DateTimeKind.Utc).AddTicks(5444), new DateTime(2024, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "6011000990139424" },
                    { 4, 7000000f, "101", new DateTime(2024, 12, 30, 11, 6, 1, 892, DateTimeKind.Utc).AddTicks(5445), new DateTime(2027, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null, "3530111333300000" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CountryCode", "CreationDate", "Email", "FirstName", "Image", "LastName", "Nationality", "Password", "Phone", "UpdateDate", "UserType" },
                values: new object[,]
                {
                    { 1, "JO", new DateTime(2024, 12, 30, 11, 6, 1, 892, DateTimeKind.Utc).AddTicks(5135), "ahmad.ali@example.com", "Ahmad", null, "Ali", "Jordanian", "hashedpassword1", "+962790123456", null, "Admin" },
                    { 2, "SY", new DateTime(2024, 12, 30, 11, 6, 1, 892, DateTimeKind.Utc).AddTicks(5139), "obada.saleh@example.com", "Obada", null, "Saleh", "Syrian", "hashedpassword2", "+962790654321", null, "Customer" }
                });

            migrationBuilder.InsertData(
                table: "Trips",
                columns: new[] { "Id", "CategoryId", "CreationDate", "Description", "Image", "Name", "Price", "Unit", "UpdateDate" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2024, 12, 30, 11, 6, 1, 892, DateTimeKind.Utc).AddTicks(5380), "A guided tour exploring the ancient city of Petra.", "petra_tour.jpg", "Petra Historical Tour", 120f, "Per Person", null },
                    { 2, 1, new DateTime(2024, 12, 30, 11, 6, 1, 892, DateTimeKind.Utc).AddTicks(5382), "Visit the well-preserved Roman ruins in Jerash.", "jerash_ruins.jpg", "Jerash Ruins Tour", 90f, "Per Person", null },
                    { 3, 2, new DateTime(2024, 12, 30, 11, 6, 1, 892, DateTimeKind.Utc).AddTicks(5384), "Full-day pass to the largest amusement park in the region.", "amusement_park.jpg", "Amusement Park Adventure", 70f, "Per Person", null },
                    { 4, 2, new DateTime(2024, 12, 30, 11, 6, 1, 892, DateTimeKind.Utc).AddTicks(5385), "Enjoy water rides and pools at the best water park.", "water_park.jpg", "Water Park Experience", 50f, "Per Person", null },
                    { 5, 3, new DateTime(2024, 12, 30, 11, 6, 1, 892, DateTimeKind.Utc).AddTicks(5387), "Explore the Red Sea on a luxury cruise with meals included.", "red_sea_cruise.jpg", "Red Sea Cruise", 250f, "Per Person", null },
                    { 6, 3, new DateTime(2024, 12, 30, 11, 6, 1, 892, DateTimeKind.Utc).AddTicks(5388), "Visit beautiful islands and enjoy snorkeling and diving.", "island_hopping.jpg", "Island Hopping Tour", 300f, "Per Person", null },
                    { 7, 4, new DateTime(2024, 12, 30, 11, 6, 1, 892, DateTimeKind.Utc).AddTicks(5389), "Conquer challenging rock formations with expert guides.", "rock_climbing.jpg", "Rock Climbing Adventure", 150f, "Per Person", null },
                    { 8, 4, new DateTime(2024, 12, 30, 11, 6, 1, 892, DateTimeKind.Utc).AddTicks(5390), "Experience the thrill of a 4x4 desert safari and camel rides.", "desert_safari.jpg", "Desert Safari Adventure", 200f, "Per Person", null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_PaymentMethodId",
                table: "Orders",
                column: "PaymentMethodId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderTrips_OrderId",
                table: "OrderTrips",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderTrips_TripId",
                table: "OrderTrips",
                column: "TripId");

            migrationBuilder.CreateIndex(
                name: "IX_Testimoials_CustomerId",
                table: "Testimoials",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Trips_CategoryId",
                table: "Trips",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderTrips");

            migrationBuilder.DropTable(
                name: "Testimoials");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Trips");

            migrationBuilder.DropTable(
                name: "PaymentMethods");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
