using Microsoft.AspNetCore.Mvc;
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

        // Add Movie page (GET - shows the form)
        [HttpGet]
        public IActionResult AddMovie()
        {
            return View();
        }


        // View all movies
        public IActionResult ViewMovies()
        {
            var movies = _context.Movies.ToList();
            return View(movies);
        }



        // Add Movie page (POST - handles form submission)
        [HttpPost]
        public IActionResult AddMovie(Movie movie)
        {
            if (ModelState.IsValid)
            {
                _context.Movies.Add(movie);
                _context.SaveChanges();

                // Show confirmation or clear form
                return View("Confirmation", movie);
            }
            else
            {
                // Return to form with validation errors
                return View(movie);
            }
        }
    }
}