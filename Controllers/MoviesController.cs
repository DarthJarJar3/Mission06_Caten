using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mission06_Caten.Models;

namespace Mission06_Caten.Controllers
{
    public class MoviesController : Controller
    {
        private readonly MovieContext _context;

        public MoviesController(MovieContext context)
        {
            _context = context;
        }

        // GET: List all movies
        public IActionResult Index()
        {
            var movies = _context.Movies
                .Include(m => m.MovieCategories)
                .ThenInclude(mc => mc.Category)
                .ToList();

            return View(movies);
        }

        // GET: Show the form (NO [HttpPost] attribute, NO parameters)
        public IActionResult Create()
        {
            ViewBag.Categories = _context.Categories.ToList();
            ViewBag.Ratings = new List<string> { "G", "PG", "PG-13", "R" };
            return View();
        }

        // POST: Handle form submission (HAS [HttpPost] attribute, HAS parameters)
        [HttpPost]
        public IActionResult Create(Movie movie, int[] selectedCategories)
        {
            // Check if at least one category was selected
            if (selectedCategories == null || selectedCategories.Length == 0)
            {
                ModelState.AddModelError("", "Please select at least one category.");
                ViewBag.Categories = _context.Categories.ToList();
                ViewBag.Ratings = new List<string> { "G", "PG", "PG-13", "R" };
                return View(movie);
            }

            // Check if the model is valid (all required fields filled)
            if (ModelState.IsValid)
            {
                // Add the movie to the database
                _context.Movies.Add(movie);
                _context.SaveChanges();  // Save to get the MovieId

                // Create the relationships between movie and categories
                foreach (var categoryId in selectedCategories)
                {
                    var movieCategory = new MovieCategory
                    {
                        MovieId = movie.MovieId,
                        CategoryId = categoryId
                    };
                    _context.MovieCategories.Add(movieCategory);
                }

                _context.SaveChanges();  // Save the relationships

                // Redirect to the Index page
                return RedirectToAction("Index");
            }

            // If we got here, something went wrong, redisplay form
            ViewBag.Categories = _context.Categories.ToList();
            ViewBag.Ratings = new List<string> { "G", "PG", "PG-13", "R" };
            return View(movie);
        }


        // POST: Delete a movie
        [HttpPost]
        public IActionResult Delete(int id)
        {
            // Find the movie
            var movie = _context.Movies
                .Include(m => m.MovieCategories)
                .FirstOrDefault(m => m.MovieId == id);

            if (movie == null)
            {
                return NotFound();
            }

            // Remove the movie-category relationships first
            _context.MovieCategories.RemoveRange(movie.MovieCategories);

            // Remove the movie
            _context.Movies.Remove(movie);

            // Save changes
            _context.SaveChanges();

            // Redirect back to the list
            return RedirectToAction("Index");
        }
    }
}