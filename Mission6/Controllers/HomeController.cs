using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mission6.Models;

namespace Mission6.Controllers
{
    public class HomeController : Controller
    {
        private MovieContext _context;

        public HomeController(MovieContext context)
        {
            _context = context;
        }

        // Home page
        public IActionResult Index()
        {
            return View();
        }

        // Get to Know Joel page
        public IActionResult GetToKnowJoel()
        {
            return View();
        }

        // View all movies
        public IActionResult ViewMovies()
        {
            // Include Category to get CategoryName for display
            var movies = _context.Movies
                .Include(m => m.Category)
                .OrderBy(m => m.Title)
                .ToList();

            return View(movies);
        }

        // Add Movie page (GET - shows the form)
        [HttpGet]
        public IActionResult AddMovie()
        {
            // Pass categories to the view for the dropdown
            ViewBag.Categories = _context.Categories.OrderBy(c => c.CategoryName).ToList();
            return View();
        }

        // Add Movie page (POST - handles form submission)
        [HttpPost]
        public IActionResult AddMovie(Movie movie)
        {
            if (ModelState.IsValid)
            {
                _context.Movies.Add(movie);
                _context.SaveChanges();

                return RedirectToAction("ViewMovies");
            }
            else
            {
                // Return to form with validation errors
                ViewBag.Categories = _context.Categories.OrderBy(c => c.CategoryName).ToList();
                return View(movie);
            }
        }

        // Edit Movie (GET - shows the form with existing data)
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var movie = _context.Movies.Find(id);

            if (movie == null)
            {
                return NotFound();
            }

            ViewBag.Categories = _context.Categories.OrderBy(c => c.CategoryName).ToList();
            return View(movie);
        }

        // Edit Movie (POST - saves the changes)
        [HttpPost]
        public IActionResult Edit(Movie movie)
        {
            if (ModelState.IsValid)
            {
                _context.Movies.Update(movie);
                _context.SaveChanges();

                return RedirectToAction("ViewMovies");
            }
            else
            {
                ViewBag.Categories = _context.Categories.OrderBy(c => c.CategoryName).ToList();
                return View(movie);
            }
        }

        // Delete Movie (GET - shows confirmation page)
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var movie = _context.Movies
                .Include(m => m.Category)
                .FirstOrDefault(m => m.MovieId == id);

            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // Delete Movie (POST - actually deletes the movie)
        [HttpPost]
        public IActionResult DeleteConfirmed(int movieId)
        {
            var movie = _context.Movies.Find(movieId);

            if (movie != null)
            {
                _context.Movies.Remove(movie);
                _context.SaveChanges();
            }

            return RedirectToAction("ViewMovies");
        }
    }
}