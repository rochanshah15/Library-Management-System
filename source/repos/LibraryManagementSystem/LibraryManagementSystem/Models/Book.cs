using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    public class Book
    {
        [Key]
        public int BookId { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Author is required")]
        [StringLength(100)]
        public string Author { get; set; } = string.Empty;

        [StringLength(20)]
        [Display(Name = "ISBN")]
        public string? ISBN { get; set; }

        [StringLength(50)]
        public string? Category { get; set; }

        [Required(ErrorMessage = "Quantity is required")]
        [Range(0, 1000, ErrorMessage = "Quantity must be between 0 and 1000")]
        public int Quantity { get; set; }

        [Required]
        [Range(0, 1000, ErrorMessage = "Available copies must be between 0 and 1000")]
        [Display(Name = "Available Copies")]
        public int AvailableCopies { get; set; }

        // Navigation property
        public ICollection<IssuedBook>? IssuedBooks { get; set; }
    }
}
