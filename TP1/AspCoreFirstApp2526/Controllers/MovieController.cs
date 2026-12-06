using AspCoreFirstApp2526.Models;
using Microsoft.AspNetCore.Mvc;

namespace AspCoreFirstApp2526.Controllers
{
    public class MovieController : Controller
    {
        [Route("Movie")]
        [Route("Movie/Index")]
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

        [Route("Movie/Edit/{id:int}")]
        public IActionResult Edit(int id)
        {
            return Content("Test Id" + id);
        }

        [Route("Movie/released/{year:int:length(4)}/{month:int:range(1,12)?}")]
        public IActionResult ByRelease(int year, int? month)
        {
            return Content("Year=" + year + " Month=" + month);
        }
    }
}
