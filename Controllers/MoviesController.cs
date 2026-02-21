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

        // 1. LIST: See all movies in the collection
        public IActionResult Index()
        {
            var movies = _context.Movies
                .Include(m => m.Category)
                .OrderBy(m => m.Title)
                .ToList();

            return View(movies);
        }

        // GET: Create form
        public IActionResult Create()
        {
            // Changed .OrderBy(x => x.Category) to .OrderBy(x => x.CategoryName)
            ViewBag.Categories = _context.Categories.OrderBy(x => x.CategoryName).ToList();
            ViewBag.Ratings = new List<string> { "G", "PG", "PG-13", "R" };
            return View("Create");
        }

        // 2. CREATE: Add new movies
        [HttpPost]
        public IActionResult Create(Movie response)
        {
            if (ModelState.IsValid)
            {
                _context.Movies.Add(response);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.Categories = _context.Categories.OrderBy(x => x.CategoryName).ToList();
            ViewBag.Ratings = new List<string> { "G", "PG", "PG-13", "R" };
            return View(response);
        }

        // GET: Edit form
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var movie = _context.Movies.Single(x => x.MovieId == id);
            ViewBag.Categories = _context.Categories.OrderBy(x => x.CategoryName).ToList();
            ViewBag.Ratings = new List<string> { "G", "PG", "PG-13", "R" };

            // Your Create and Edit views are separate now, so we return "Edit"
            return View("Edit", movie);
        }

        // 3. UPDATE: Save changes to existing movies
        [HttpPost]
        public IActionResult Edit(Movie updatedInfo)
        {
            if (ModelState.IsValid)
            {
                _context.Movies.Update(updatedInfo);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.Categories = _context.Categories.OrderBy(x => x.CategoryName).ToList();
            ViewBag.Ratings = new List<string> { "G", "PG", "PG-13", "R" };
            return View("Edit", updatedInfo);
        }

        // 4. DELETE: Confirm Delete page
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var movie = _context.Movies.Single(x => x.MovieId == id);
            return View(movie);
        }

        [HttpPost]
        public IActionResult Delete(Movie movie)
        {
            _context.Movies.Remove(movie);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}