using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EquipmentBorrowingSystem.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BorrowRecords",
                columns: table => new
                {
                    BorrowId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EquipmentName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    BorrowerName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    BorrowDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BorrowRecords", x => x.BorrowId);
                });

            migrationBuilder.InsertData(
                table: "BorrowRecords",
                columns: new[] { "BorrowId", "BorrowDate", "BorrowerName", "DueDate", "EquipmentName", "Remarks", "Status" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 5, 14, 0, 0, 0, 0, DateTimeKind.Local), "Jake Bataluna", new DateTime(2026, 5, 17, 0, 0, 0, 0, DateTimeKind.Local), "Projector", "Handle with care", "Borrowed" },
                    { 2, new DateTime(2026, 5, 9, 0, 0, 0, 0, DateTimeKind.Local), "Lester Batucan", new DateTime(2026, 5, 12, 0, 0, 0, 0, DateTimeKind.Local), "Laptop", "", "Overdue" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BorrowRecords");
        }
    }
}
