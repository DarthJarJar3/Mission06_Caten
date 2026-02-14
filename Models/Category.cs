using System.ComponentModel.DataAnnotations;

namespace Mission06_Caten.Models
{

    public class Category
    {
        public int CategoryId { get; set; }

        [Required]
        public string CategoryName { get; set; } = string.Empty;

        public ICollection<MovieCategory> MovieCategories { get; set; } = new List<MovieCategory>();
    }
}