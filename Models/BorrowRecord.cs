using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EquipmentBorrowingSystem.Models
{
    public class BorrowRecord
    {
        [Key]
        public int BorrowId { get; set; }

        // Foreign key to Equipment
        [Required(ErrorMessage = "Equipment is required.")]
        [Display(Name = "Equipment")]
        public int EquipmentId { get; set; }

        [ForeignKey("EquipmentId")]
        public Equipment? Equipment { get; set; }

        [NotMapped]
        [Required(ErrorMessage = "Equipment name is required.")]
        [StringLength(100, ErrorMessage = "Equipment name cannot exceed 100 characters.")]
        [Display(Name = "Equipment")]
        public string EquipmentName { get; set; } = string.Empty;

        // Foreign key to Borrower
        [Required(ErrorMessage = "Borrower is required.")]
        [Display(Name = "Borrower")]
        public int BorrowerId { get; set; }

        [ForeignKey("BorrowerId")]
        public Borrower? Borrower { get; set; }

        [NotMapped]
        [Required(ErrorMessage = "Borrower name is required.")]
        [StringLength(100, ErrorMessage = "Borrower name cannot exceed 100 characters.")]
        [Display(Name = "Borrower")]
        public string BorrowerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Borrow date is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Borrow Date")]
        public DateTime BorrowDate { get; set; }

        [Required(ErrorMessage = "Due date is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Due Date")]
        public DateTime DueDate { get; set; }

        [Required(ErrorMessage = "Status is required.")]
        [StringLength(50)]
        public string Status { get; set; } = string.Empty;

        [StringLength(200)]
        public string? Remarks { get; set; }
    }
}
