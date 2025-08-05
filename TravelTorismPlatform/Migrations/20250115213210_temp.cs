using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TravelTorismPlatform.Migrations
{
    public partial class temp : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Visits",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserIPAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Visits", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreationDate",
                value: new DateTime(2025, 1, 15, 21, 32, 10, 190, DateTimeKind.Utc).AddTicks(4407));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreationDate",
                value: new DateTime(2025, 1, 15, 21, 32, 10, 190, DateTimeKind.Utc).AddTicks(4410));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreationDate",
                value: new DateTime(2025, 1, 15, 21, 32, 10, 190, DateTimeKind.Utc).AddTicks(4411));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreationDate",
                value: new DateTime(2025, 1, 15, 21, 32, 10, 190, DateTimeKind.Utc).AddTicks(4412));

            migrationBuilder.UpdateData(
                table: "PaymentMethods",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreationDate",
                value: new DateTime(2025, 1, 15, 21, 32, 10, 190, DateTimeKind.Utc).AddTicks(4454));

            migrationBuilder.UpdateData(
                table: "PaymentMethods",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreationDate",
                value: new DateTime(2025, 1, 15, 21, 32, 10, 190, DateTimeKind.Utc).AddTicks(4456));

            migrationBuilder.UpdateData(
                table: "PaymentMethods",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreationDate",
                value: new DateTime(2025, 1, 15, 21, 32, 10, 190, DateTimeKind.Utc).AddTicks(4458));

            migrationBuilder.UpdateData(
                table: "PaymentMethods",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreationDate",
                value: new DateTime(2025, 1, 15, 21, 32, 10, 190, DateTimeKind.Utc).AddTicks(4460));

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreationDate",
                value: new DateTime(2025, 1, 15, 21, 32, 10, 190, DateTimeKind.Utc).AddTicks(4429));

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreationDate",
                value: new DateTime(2025, 1, 15, 21, 32, 10, 190, DateTimeKind.Utc).AddTicks(4431));

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreationDate",
                value: new DateTime(2025, 1, 15, 21, 32, 10, 190, DateTimeKind.Utc).AddTicks(4432));

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreationDate",
                value: new DateTime(2025, 1, 15, 21, 32, 10, 190, DateTimeKind.Utc).AddTicks(4433));

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreationDate",
                value: new DateTime(2025, 1, 15, 21, 32, 10, 190, DateTimeKind.Utc).AddTicks(4434));

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreationDate",
                value: new DateTime(2025, 1, 15, 21, 32, 10, 190, DateTimeKind.Utc).AddTicks(4435));

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreationDate",
                value: new DateTime(2025, 1, 15, 21, 32, 10, 190, DateTimeKind.Utc).AddTicks(4436));

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreationDate",
                value: new DateTime(2025, 1, 15, 21, 32, 10, 190, DateTimeKind.Utc).AddTicks(4437));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreationDate",
                value: new DateTime(2025, 1, 15, 21, 32, 10, 190, DateTimeKind.Utc).AddTicks(4259));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreationDate",
                value: new DateTime(2025, 1, 15, 21, 32, 10, 190, DateTimeKind.Utc).AddTicks(4263));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Visits");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreationDate",
                value: new DateTime(2024, 12, 30, 11, 6, 1, 892, DateTimeKind.Utc).AddTicks(5353));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreationDate",
                value: new DateTime(2024, 12, 30, 11, 6, 1, 892, DateTimeKind.Utc).AddTicks(5355));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreationDate",
                value: new DateTime(2024, 12, 30, 11, 6, 1, 892, DateTimeKind.Utc).AddTicks(5357));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreationDate",
                value: new DateTime(2024, 12, 30, 11, 6, 1, 892, DateTimeKind.Utc).AddTicks(5358));

            migrationBuilder.UpdateData(
                table: "PaymentMethods",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreationDate",
                value: new DateTime(2024, 12, 30, 11, 6, 1, 892, DateTimeKind.Utc).AddTicks(5440));

            migrationBuilder.UpdateData(
                table: "PaymentMethods",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreationDate",
                value: new DateTime(2024, 12, 30, 11, 6, 1, 892, DateTimeKind.Utc).AddTicks(5442));

            migrationBuilder.UpdateData(
                table: "PaymentMethods",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreationDate",
                value: new DateTime(2024, 12, 30, 11, 6, 1, 892, DateTimeKind.Utc).AddTicks(5444));

            migrationBuilder.UpdateData(
                table: "PaymentMethods",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreationDate",
                value: new DateTime(2024, 12, 30, 11, 6, 1, 892, DateTimeKind.Utc).AddTicks(5445));

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreationDate",
                value: new DateTime(2024, 12, 30, 11, 6, 1, 892, DateTimeKind.Utc).AddTicks(5380));

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreationDate",
                value: new DateTime(2024, 12, 30, 11, 6, 1, 892, DateTimeKind.Utc).AddTicks(5382));

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreationDate",
                value: new DateTime(2024, 12, 30, 11, 6, 1, 892, DateTimeKind.Utc).AddTicks(5384));

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreationDate",
                value: new DateTime(2024, 12, 30, 11, 6, 1, 892, DateTimeKind.Utc).AddTicks(5385));

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreationDate",
                value: new DateTime(2024, 12, 30, 11, 6, 1, 892, DateTimeKind.Utc).AddTicks(5387));

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreationDate",
                value: new DateTime(2024, 12, 30, 11, 6, 1, 892, DateTimeKind.Utc).AddTicks(5388));

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreationDate",
                value: new DateTime(2024, 12, 30, 11, 6, 1, 892, DateTimeKind.Utc).AddTicks(5389));

            migrationBuilder.UpdateData(
                table: "Trips",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreationDate",
                value: new DateTime(2024, 12, 30, 11, 6, 1, 892, DateTimeKind.Utc).AddTicks(5390));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreationDate",
                value: new DateTime(2024, 12, 30, 11, 6, 1, 892, DateTimeKind.Utc).AddTicks(5135));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreationDate",
                value: new DateTime(2024, 12, 30, 11, 6, 1, 892, DateTimeKind.Utc).AddTicks(5139));
        }
    }
}
