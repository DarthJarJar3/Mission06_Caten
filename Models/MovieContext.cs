using Microsoft.EntityFrameworkCore;

namespace Mission06_Caten.Models
{
    public class MovieContext : DbContext
    {
        public MovieContext(DbContextOptions<MovieContext> options)
            : base(options)
        {
        }

        // The provided database has a table named "Movies"
        public DbSet<Movie> Movies { get; set; }

        // The provided database has a table named "Categories"
        public DbSet<Category> Categories { get; set; }
    }
}