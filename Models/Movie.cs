using System.ComponentModel.DataAnnotations;

namespace Mission06_Caten.Models
{
    public class Movie
    {
        public int MovieId { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Director { get; set; } = string.Empty;  // ADD THIS LINE

        [Required]
        public int Year { get; set; }

        [Required]
        public string Rating { get; set; } = string.Empty;

        public string? LentTo { get; set; }

        public bool Edited { get; set; }

        [StringLength(25)]
        public string? Notes { get; set; }

        public ICollection<MovieCategory> MovieCategories { get; set; } = new List<MovieCategory>();
    }
}