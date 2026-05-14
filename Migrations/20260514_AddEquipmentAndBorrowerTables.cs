using System;
using EquipmentBorrowingSystem.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EquipmentBorrowingSystem.Migrations
{
    /// <summary>
    /// Adds Equipment and Borrower tables and refactors BorrowRecords
    /// to use foreign keys instead of plain string fields.
    /// </summary>
    [DbContext(typeof(AppDbContext))]
    [Migration("20260514_AddEquipmentAndBorrowerTables")]
    public partial class AddEquipmentAndBorrowerTables : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // ----------------------------------------------------------------
            // 1. Create Equipment table
            // ----------------------------------------------------------------
            migrationBuilder.CreateTable(
                name: "Equipments",
                columns: table => new
                {
                    EquipmentId   = table.Column<int>(type: "int", nullable: false)
                                        .Annotation("SqlServer:Identity", "1, 1"),
                    EquipmentName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Category      = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Description   = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IsAvailable   = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Equipments", x => x.EquipmentId);
                });

            // ----------------------------------------------------------------
            // 2. Create Borrowers table
            // ----------------------------------------------------------------
            migrationBuilder.CreateTable(
                name: "Borrowers",
                columns: table => new
                {
                    BorrowerId    = table.Column<int>(type: "int", nullable: false)
                                        .Annotation("SqlServer:Identity", "1, 1"),
                    BorrowerName  = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email         = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ContactNumber = table.Column<string>(type: "nvarchar(20)",  maxLength: 20,  nullable: true),
                    Department    = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Borrowers", x => x.BorrowerId);
                });

            // ----------------------------------------------------------------
            // 3. Seed Equipment
            // ----------------------------------------------------------------
            migrationBuilder.Sql("""
                SET IDENTITY_INSERT Equipments ON;

                INSERT INTO Equipments (EquipmentId, EquipmentName, Category, Description, IsAvailable)
                VALUES
                    (1, 'Projector', 'AV Equipment', 'HD projector for presentations', 0),
                    (2, 'Laptop', 'Computing', 'Dell laptop 16GB RAM', 0),
                    (3, 'Camera', 'AV Equipment', 'DSLR camera with tripod', 1),
                    (4, 'Drone', 'AV Equipment', 'DJI Mini drone', 1);

                SET IDENTITY_INSERT Equipments OFF;
                """);

            // ----------------------------------------------------------------
            // 4. Seed Borrowers
            // ----------------------------------------------------------------
            migrationBuilder.Sql("""
                SET IDENTITY_INSERT Borrowers ON;

                INSERT INTO Borrowers (BorrowerId, BorrowerName, Email, ContactNumber, Department)
                VALUES
                    (1, 'Jake Bataluna', 'jake@school.edu', '09171234567', 'IT Department'),
                    (2, 'Lester Batucan', 'lester@school.edu', '09189876543', 'Engineering');

                SET IDENTITY_INSERT Borrowers OFF;
                """);

            // ----------------------------------------------------------------
            // 5. Add FK columns to BorrowRecords
            // ----------------------------------------------------------------
            migrationBuilder.AddColumn<int>(
                name: "EquipmentId",
                table: "BorrowRecords",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "BorrowerId",
                table: "BorrowRecords",
                type: "int",
                nullable: false,
                defaultValue: 0);

            // ----------------------------------------------------------------
            // 6. Back-fill FK values for existing rows using the old string columns.
            // ----------------------------------------------------------------
            migrationBuilder.Sql("""
                UPDATE br
                SET EquipmentId = e.EquipmentId
                FROM BorrowRecords br
                INNER JOIN Equipments e ON br.EquipmentName = e.EquipmentName;
                """);

            migrationBuilder.Sql("""
                UPDATE br
                SET BorrowerId = b.BorrowerId
                FROM BorrowRecords br
                INNER JOIN Borrowers b ON br.BorrowerName = b.BorrowerName;
                """);

            migrationBuilder.Sql("UPDATE BorrowRecords SET EquipmentId = 1 WHERE EquipmentId = 0;");
            migrationBuilder.Sql("UPDATE BorrowRecords SET BorrowerId = 1 WHERE BorrowerId = 0;");

            // ----------------------------------------------------------------
            // 7. Drop the old plain-string columns that are now replaced by FKs
            // ----------------------------------------------------------------
            migrationBuilder.DropColumn(name: "EquipmentName", table: "BorrowRecords");
            migrationBuilder.DropColumn(name: "BorrowerName",  table: "BorrowRecords");

            // ----------------------------------------------------------------
            // 8. Add FK constraints
            // ----------------------------------------------------------------
            migrationBuilder.AddForeignKey(
                name: "FK_BorrowRecords_Equipments_EquipmentId",
                table: "BorrowRecords",
                column: "EquipmentId",
                principalTable: "Equipments",
                principalColumn: "EquipmentId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BorrowRecords_Borrowers_BorrowerId",
                table: "BorrowRecords",
                column: "BorrowerId",
                principalTable: "Borrowers",
                principalColumn: "BorrowerId",
                onDelete: ReferentialAction.Restrict);

            // ----------------------------------------------------------------
            // 9. Add indexes on FK columns for query performance
            // ----------------------------------------------------------------
            migrationBuilder.CreateIndex(
                name: "IX_BorrowRecords_EquipmentId",
                table: "BorrowRecords",
                column: "EquipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_BorrowRecords_BorrowerId",
                table: "BorrowRecords",
                column: "BorrowerId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Reverse FK constraints
            migrationBuilder.DropForeignKey(name: "FK_BorrowRecords_Equipments_EquipmentId", table: "BorrowRecords");
            migrationBuilder.DropForeignKey(name: "FK_BorrowRecords_Borrowers_BorrowerId",   table: "BorrowRecords");

            // Reverse indexes
            migrationBuilder.DropIndex(name: "IX_BorrowRecords_EquipmentId", table: "BorrowRecords");
            migrationBuilder.DropIndex(name: "IX_BorrowRecords_BorrowerId",  table: "BorrowRecords");

            // Restore plain-string columns
            migrationBuilder.AddColumn<string>(
                name: "EquipmentName",
                table: "BorrowRecords",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "BorrowerName",
                table: "BorrowRecords",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            // Remove FK columns
            migrationBuilder.DropColumn(name: "EquipmentId", table: "BorrowRecords");
            migrationBuilder.DropColumn(name: "BorrowerId",  table: "BorrowRecords");

            // Drop new tables
            migrationBuilder.DropTable(name: "Equipments");
            migrationBuilder.DropTable(name: "Borrowers");
        }
    }
}
