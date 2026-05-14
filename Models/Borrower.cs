using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EquipmentBorrowingSystem.Models
{
    public class Borrower
    {
        [Key]
        public int BorrowerId { get; set; }

        [Required(ErrorMessage = "Borrower name is required.")]
        [StringLength(100, ErrorMessage = "Borrower name cannot exceed 100 characters.")]
        [Display(Name = "Borrower Name")]
        public string BorrowerName { get; set; } = string.Empty;

        [StringLength(100)]
        [EmailAddress]
        [Display(Name = "Email")]
        public string? Email { get; set; }

        [StringLength(20)]
        [Display(Name = "Contact Number")]
        public string? ContactNumber { get; set; }

        [StringLength(100)]
        [Display(Name = "Department")]
        public string? Department { get; set; }

        // Navigation property
        public ICollection<BorrowRecord> BorrowRecords { get; set; } = new List<BorrowRecord>();
    }
}
