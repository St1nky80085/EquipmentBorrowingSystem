using Microsoft.EntityFrameworkCore;
using EquipmentBorrowingSystem.Models;

namespace EquipmentBorrowingSystem.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<BorrowRecord> BorrowRecords { get; set; }
        public DbSet<Equipment> Equipments { get; set; }
        public DbSet<Borrower> Borrowers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // BorrowRecord -> Equipment (many-to-one)
            modelBuilder.Entity<BorrowRecord>()
                .HasOne(br => br.Equipment)
                .WithMany(e => e.BorrowRecords)
                .HasForeignKey(br => br.EquipmentId)
                .OnDelete(DeleteBehavior.Restrict);

            // BorrowRecord -> Borrower (many-to-one)
            modelBuilder.Entity<BorrowRecord>()
                .HasOne(br => br.Borrower)
                .WithMany(b => b.BorrowRecords)
                .HasForeignKey(br => br.BorrowerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed Equipment data
            modelBuilder.Entity<Equipment>().HasData(
                new Equipment { EquipmentId = 1, EquipmentName = "Projector", Category = "AV Equipment", Description = "HD projector for presentations", IsAvailable = false },
                new Equipment { EquipmentId = 2, EquipmentName = "Laptop",    Category = "Computing",    Description = "Dell laptop 16GB RAM",            IsAvailable = false },
                new Equipment { EquipmentId = 3, EquipmentName = "Camera",    Category = "AV Equipment", Description = "DSLR camera with tripod",          IsAvailable = true  },
                new Equipment { EquipmentId = 4, EquipmentName = "Drone",     Category = "AV Equipment", Description = "DJI Mini drone",                   IsAvailable = true  }
            );

            // Seed Borrower data
            modelBuilder.Entity<Borrower>().HasData(
                new Borrower { BorrowerId = 1, BorrowerName = "Jake Bataluna",  Email = "jake@school.edu",   ContactNumber = "09171234567", Department = "IT Department"  },
                new Borrower { BorrowerId = 2, BorrowerName = "Lester Batucan", Email = "lester@school.edu", ContactNumber = "09189876543", Department = "Engineering"    }
            );

            // Seed BorrowRecord data (now using FKs)
            modelBuilder.Entity<BorrowRecord>().HasData(
                new BorrowRecord
                {
                    BorrowId    = 1,
                    EquipmentId = 1,
                    BorrowerId  = 1,
                    BorrowDate  = new DateTime(2026, 5, 14),
                    DueDate     = new DateTime(2026, 5, 17),
                    Status      = "Borrowed",
                    Remarks     = "Handle with care"
                },
                new BorrowRecord
                {
                    BorrowId    = 2,
                    EquipmentId = 2,
                    BorrowerId  = 2,
                    BorrowDate  = new DateTime(2026, 5, 9),
                    DueDate     = new DateTime(2026, 5, 12),
                    Status      = "Overdue",
                    Remarks     = ""
                }
            );
        }
    }
}
