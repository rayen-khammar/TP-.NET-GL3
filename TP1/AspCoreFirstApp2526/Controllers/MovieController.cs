using AspCoreFirstApp2526.Models;
using Microsoft.AspNetCore.Mvc;

namespace AspCoreFirstApp2526.Controllers
{
    public class MovieController : Controller
    {
        // GET: /Movie/Index
        public IActionResult Index()
        {
            List<Movie> movies = new List<Movie>()
            {
                new Movie { Id = 2, Name = "Movie 2" },
                new Movie { Id = 3, Name = "Movie 3" },
                new Movie { Id = 4, Name = "Movie 4" },
            };
            return View(movies);
        }
        // GET: /Movie/Edit/1
        public IActionResult Edit(int id)
        {
            return Content("Test Id" + id);
        }
        public IActionResult ByRelease(int year, int? month)
        {
            return Content("Year=" + year + " Month=" + month);
        }
    }
}