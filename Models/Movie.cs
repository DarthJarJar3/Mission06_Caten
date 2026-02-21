using System.ComponentModel.DataAnnotations;

namespace Mission06_Caten.Models
{
    public class Movie
    {
        [Key]
        [Required]
        public int MovieId { get; set; }

        // Make this nullable just in case Joel's DB has orphaned movies
        public int? CategoryId { get; set; }
        public Category? Category { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        public string Title { get; set; } = string.Empty;

        // Removed [Required] to allow the existing DB to load correctly
        public string? Director { get; set; }

        // Removed [Required] here to fix the "ordinal 3" crash
        [Range(1888, 2026, ErrorMessage = "Year must be between 1888 and 2026.")]
        public int? Year { get; set; }

        public string? Rating { get; set; }

        [Required]
        public bool Edited { get; set; }

        [Required]
        public bool CopiedToPlex { get; set; }

        public string? LentTo { get; set; }

        [StringLength(25)]
        public string? Notes { get; set; }
    }
}