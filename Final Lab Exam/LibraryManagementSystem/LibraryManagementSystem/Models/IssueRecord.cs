using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystem.Models
{
    public class IssueRecord
    {
        [Key]
        public int IssueRecordId { get; set; }

        [Required]
        [Display(Name = "Book")]
        public int BookId { get; set; }

        [Required]
        [Display(Name = "Member")]
        public int MemberId { get; set; }

        [Required]
        [Display(Name = "Issue Date")]
        [DataType(DataType.Date)]
        public DateTime IssueDate { get; set; } = DateTime.Now;

        [Display(Name = "Due Date")]
        [DataType(DataType.Date)]
        public DateTime DueDate { get; set; }

        [Display(Name = "Return Date")]
        [DataType(DataType.Date)]
        public DateTime? ReturnDate { get; set; }

        [Display(Name = "Status")]
        public string Status { get; set; } = "Issued"; // Issued, Returned, Overdue

        [Display(Name = "Fine Amount")]
        [Range(0, 10000, ErrorMessage = "Fine amount must be between 0 and 10000")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal FineAmount { get; set; } = 0;

        [StringLength(200, ErrorMessage = "Notes cannot exceed 200 characters")]
        [DataType(DataType.MultilineText)]
        public string? Notes { get; set; }

        // Navigation properties
        [ForeignKey("BookId")]
        public virtual Book? Book { get; set; }

        [ForeignKey("MemberId")]
        public virtual Member? Member { get; set; }

        [Display(Name = "Is Overdue")]
        public bool IsOverdue => ReturnDate == null && DateTime.Now > DueDate;

        [Display(Name = "Days Overdue")]
        public int DaysOverdue
        {
            get
            {
                if (ReturnDate != null) return 0;
                if (DateTime.Now <= DueDate) return 0;
                return (DateTime.Now - DueDate).Days;
            }
        }
    }
}
