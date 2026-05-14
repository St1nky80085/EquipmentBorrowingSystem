using Microsoft.EntityFrameworkCore;
using EquipmentBorrowingSystem.Models;

namespace EquipmentBorrowingSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<BorrowRecord> BorrowRecords { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed sample data
            modelBuilder.Entity<BorrowRecord>().HasData(
                new BorrowRecord
                {
                    BorrowId = 1,
                    EquipmentName = "Projector",
                    BorrowerName = "Jake Bataluna",
                    BorrowDate = DateTime.Now.Date,
                    DueDate = DateTime.Now.AddDays(3).Date,
                    Status = "Borrowed",
                    Remarks = "Handle with care"
                },
                new BorrowRecord
                {
                    BorrowId = 2,
                    EquipmentName = "Laptop",
                    BorrowerName = "Lester Batucan",
                    BorrowDate = DateTime.Now.AddDays(-5).Date,
                    DueDate = DateTime.Now.AddDays(-2).Date,
                    Status = "Overdue",
                    Remarks = ""
                }
            );
        }
    }
}
