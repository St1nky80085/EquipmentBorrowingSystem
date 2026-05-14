using System;
using System.ComponentModel.DataAnnotations;

namespace EquipmentBorrowingSystem.Models
{
    public class BorrowRecord
    {
        [Key]
        public int BorrowId { get; set; }

        [Required(ErrorMessage = "Equipment name is required.")]
        [StringLength(100, ErrorMessage = "Equipment name cannot exceed 100 characters.")]
        [Display(Name = "Equipment Name")]
        public string EquipmentName { get; set; }

        [Required(ErrorMessage = "Borrower name is required.")]
        [StringLength(100, ErrorMessage = "Borrower name cannot exceed 100 characters.")]
        [Display(Name = "Borrower Name")]
        public string BorrowerName { get; set; }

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
        public string Status { get; set; }

        [StringLength(200)]
        public string? Remarks { get; set; }
    }
}