using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystem.Models
{
    public class IssuedBook
    {
        [Key]
        public int IssueId { get; set; }

        [Required]
        [Display(Name = "Book")]
        public int BookId { get; set; }

        [Required]
        [Display(Name = "User ID")]
        public string UserId { get; set; } = string.Empty;

        [Required]
        [Display(Name = "User Name")]
        [StringLength(100)]
        public string UserName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Issue Date")]
        [DataType(DataType.Date)]
        public DateTime IssueDate { get; set; }

        [Required]
        [Display(Name = "Due Date")]
        [DataType(DataType.Date)]
        public DateTime DueDate { get; set; }

        [Display(Name = "Return Date")]
        [DataType(DataType.Date)]
        public DateTime? ReturnDate { get; set; }

        [Display(Name = "Fine Amount")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Fine { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Issued"; // Issued, Returned

        // Navigation property
        [ForeignKey("BookId")]
        public Book? Book { get; set; }

        /// <summary>
        /// Calculates fine based on the return date
        /// Fine = 10 rupees per day after DueDate
        /// </summary>
        public void CalculateFine()
        {
            if (ReturnDate.HasValue && ReturnDate.Value > DueDate)
            {
                int daysLate = (ReturnDate.Value - DueDate).Days;
                Fine = daysLate * 10; // 10 rupees per day
            }
            else
            {
                Fine = 0;
            }
        }
    }
}
