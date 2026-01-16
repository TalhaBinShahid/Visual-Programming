using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    public class Book
    {
        [Key]
        public int BookId { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
        [Display(Name = "Book Title")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Author is required")]
        [StringLength(100, ErrorMessage = "Author name cannot exceed 100 characters")]
        public string Author { get; set; }

        [Required(ErrorMessage = "ISBN is required")]
        [StringLength(20, MinimumLength = 10, ErrorMessage = "ISBN must be between 10 and 20 characters")]
        [RegularExpression(@"^[\d-]+$", ErrorMessage = "ISBN must contain only numbers and hyphens")]
        public string ISBN { get; set; }

        [Required(ErrorMessage = "Publisher is required")]
        [StringLength(100, ErrorMessage = "Publisher name cannot exceed 100 characters")]
        public string Publisher { get; set; }

        [Display(Name = "Publication Year")]
        [Range(1900, 2100, ErrorMessage = "Publication year must be between 1900 and 2100")]
        public int PublicationYear { get; set; }

        [Display(Name = "Number of Copies")]
        [Range(0, 1000, ErrorMessage = "Number of copies must be between 0 and 1000")]
        public int TotalCopies { get; set; }

        [Display(Name = "Available Copies")]
        [Range(0, 1000, ErrorMessage = "Available copies must be between 0 and 1000")]
        public int AvailableCopies { get; set; }

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        [DataType(DataType.MultilineText)]
        public string? Description { get; set; }

        [Display(Name = "Date Added")]
        [DataType(DataType.Date)]
        public DateTime DateAdded { get; set; } = DateTime.Now;

        // Navigation property
        public virtual ICollection<IssueRecord>? IssueRecords { get; set; }
    }
}
