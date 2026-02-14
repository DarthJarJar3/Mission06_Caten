namespace Mission06_Caten.Models
{
    public class MovieCategory
    {
        public int MovieCategoryId { get; set; }

        public int MovieId { get; set; }
        public Movie Movie { get; set; } = null!;  // null! tells C# "trust me, EF will set this"

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
    }
}