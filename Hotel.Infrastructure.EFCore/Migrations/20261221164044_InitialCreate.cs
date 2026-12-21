using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Hotel.Infrastructure.EFCore.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Clients",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PassportNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Patronymic = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BirthDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Citizenship = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clients", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RoomTypes",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Category = table.Column<int>(type: "int", nullable: false),
                    Square = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    BedNumber = table.Column<long>(type: "bigint", nullable: false),
                    HasBathroom = table.Column<bool>(type: "bit", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoomTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Rooms",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Number = table.Column<long>(type: "bigint", nullable: false),
                    Floor = table.Column<long>(type: "bigint", nullable: false),
                    HasBalcony = table.Column<bool>(type: "bit", nullable: false),
                    RoomTypeId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rooms", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Rooms_RoomTypes_RoomTypeId",
                        column: x => x.RoomTypeId,
                        principalTable: "RoomTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Bookings",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ArrivalDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DayNumber = table.Column<long>(type: "bigint", nullable: false),
                    ClientId = table.Column<long>(type: "bigint", nullable: false),
                    RoomId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bookings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Bookings_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bookings_Rooms_RoomId",
                        column: x => x.RoomId,
                        principalTable: "Rooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Clients",
                columns: new[] { "Id", "BirthDate", "Citizenship", "FirstName", "LastName", "PassportNumber", "Patronymic" },
                values: new object[,]
                {
                    { 1L, new DateTime(1990, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "РФ", "Иван", "Иванов", "1234567890", "Иванович" },
                    { 2L, new DateTime(1985, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "РФ", "Петр", "Петров", "0987654321", "Петрович" },
                    { 3L, new DateTime(1995, 10, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "РФ", "Сидор", "Сидоров", "1122334455", "Сидорович" },
                    { 4L, new DateTime(1988, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "РФ", "Константин", "Козлов", "5544332211", "Константинович" },
                    { 5L, new DateTime(1992, 7, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "USA", "John", "Smith", "AB123456", null },
                    { 6L, new DateTime(1980, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Germany", "Hans", "Müller", "C01234567", null },
                    { 7L, new DateTime(1988, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "France", "Pierre", "Dupont", "PA9876543", null },
                    { 8L, new DateTime(1992, 7, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Spain", "Carlos", "Garcia", "YA7654321", null },
                    { 9L, new DateTime(1980, 12, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Japan", "Hiroshi", "Tanaka", "N4567890", null },
                    { 10L, new DateTime(1990, 8, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Canada", "Michael", "Lee", "K9876543", null },
                    { 11L, new DateTime(1997, 2, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "РФ", "Анна", "Новикова", "4512789632", "Сергеевна" },
                    { 12L, new DateTime(1987, 9, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "РФ", "Дмитрий", "Васильев", "7812456390", "Алексеевич" },
                    { 13L, new DateTime(1994, 4, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "France", "Julie", "Bernard", "PZ453621", null },
                    { 14L, new DateTime(1991, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "UK", "Emma", "Brown", "TX893214", null },
                    { 15L, new DateTime(1996, 6, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "South Korea", "Jisoo", "Kim", "JM6723451", null }
                });

            migrationBuilder.InsertData(
                table: "RoomTypes",
                columns: new[] { "Id", "BedNumber", "Category", "HasBathroom", "Price", "Square" },
                values: new object[,]
                {
                    { 1L, 1L, 1, false, 1000m, 10m },
                    { 2L, 1L, 1, false, 2000m, 12m },
                    { 3L, 1L, 1, false, 2500m, 14m },
                    { 4L, 2L, 2, false, 4000m, 20m },
                    { 5L, 2L, 2, false, 4500m, 22m },
                    { 6L, 2L, 2, false, 5000m, 25m },
                    { 7L, 3L, 3, true, 8000m, 30m },
                    { 8L, 3L, 3, true, 8500m, 32m },
                    { 9L, 3L, 3, true, 9000m, 35m },
                    { 10L, 4L, 4, true, 15000m, 45m },
                    { 11L, 4L, 4, true, 18000m, 48m },
                    { 12L, 4L, 4, true, 20000m, 50m },
                    { 13L, 5L, 5, true, 50000m, 100m },
                    { 14L, 5L, 5, true, 75000m, 120m },
                    { 15L, 5L, 5, true, 100000m, 150m }
                });

            migrationBuilder.InsertData(
                table: "Rooms",
                columns: new[] { "Id", "Floor", "HasBalcony", "Number", "RoomTypeId" },
                values: new object[,]
                {
                    { 1L, 1L, false, 101L, 1L },
                    { 2L, 1L, false, 102L, 2L },
                    { 3L, 1L, false, 103L, 3L },
                    { 4L, 2L, false, 201L, 4L },
                    { 5L, 2L, false, 202L, 5L },
                    { 6L, 2L, false, 203L, 6L },
                    { 7L, 3L, false, 301L, 7L },
                    { 8L, 3L, false, 302L, 8L },
                    { 9L, 3L, false, 303L, 9L },
                    { 10L, 4L, true, 401L, 10L },
                    { 11L, 4L, true, 402L, 11L },
                    { 12L, 4L, true, 403L, 12L },
                    { 13L, 5L, true, 501L, 13L },
                    { 14L, 5L, true, 502L, 14L },
                    { 15L, 5L, true, 503L, 15L }
                });

            migrationBuilder.InsertData(
                table: "Bookings",
                columns: new[] { "Id", "ArrivalDate", "ClientId", "DayNumber", "RoomId" },
                values: new object[,]
                {
                    { 1L, new DateTime(2024, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1L, 3L, 1L },
                    { 2L, new DateTime(2024, 6, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 2L, 5L, 2L },
                    { 3L, new DateTime(2024, 6, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 3L, 2L, 6L },
                    { 4L, new DateTime(2024, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 4L, 4L, 5L },
                    { 5L, new DateTime(2024, 6, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 5L, 7L, 7L },
                    { 6L, new DateTime(2024, 6, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 6L, 3L, 8L },
                    { 7L, new DateTime(2024, 6, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 7L, 5L, 10L },
                    { 8L, new DateTime(2024, 7, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 8L, 2L, 11L },
                    { 9L, new DateTime(2024, 7, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 9L, 4L, 13L },
                    { 10L, new DateTime(2024, 7, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 10L, 6L, 14L },
                    { 11L, new DateTime(2024, 7, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 11L, 3L, 10L },
                    { 12L, new DateTime(2024, 7, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 12L, 4L, 10L },
                    { 13L, new DateTime(2024, 8, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 13L, 5L, 10L },
                    { 14L, new DateTime(2024, 8, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 14L, 2L, 10L },
                    { 15L, new DateTime(2024, 7, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 15L, 3L, 11L },
                    { 16L, new DateTime(2024, 8, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 3L, 6L, 11L },
                    { 17L, new DateTime(2024, 8, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 5L, 4L, 11L },
                    { 18L, new DateTime(2024, 8, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 6L, 7L, 13L },
                    { 19L, new DateTime(2024, 8, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 7L, 3L, 13L },
                    { 20L, new DateTime(2024, 8, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 8L, 5L, 14L },
                    { 21L, new DateTime(2024, 8, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 9L, 4L, 14L },
                    { 22L, new DateTime(2024, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 10L, 2L, 12L },
                    { 23L, new DateTime(2024, 9, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 11L, 3L, 12L },
                    { 24L, new DateTime(2024, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 12L, 4L, 12L }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_ClientId",
                table: "Bookings",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_RoomId",
                table: "Bookings",
                column: "RoomId");

            migrationBuilder.CreateIndex(
                name: "IX_Clients_PassportNumber",
                table: "Clients",
                column: "PassportNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Rooms_RoomTypeId",
                table: "Rooms",
                column: "RoomTypeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Bookings");

            migrationBuilder.DropTable(
                name: "Clients");

            migrationBuilder.DropTable(
                name: "Rooms");

            migrationBuilder.DropTable(
                name: "RoomTypes");
        }
    }
}
