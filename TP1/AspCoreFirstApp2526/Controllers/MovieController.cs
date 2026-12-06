using AspCoreFirstApp2526.Models;
using Microsoft.AspNetCore.Mvc;

namespace AspCoreFirstApp2526.Controllers
{
    public class MovieController : Controller
    {
        static List<Movie> movies = new List<Movie>()
        {
            new Movie { Id = 1, Name = "Inception" },
            new Movie { Id = 2, Name = "The Matrix" },
            new Movie { Id = 3, Name = "Interstellar" },
            new Movie { Id = 4, Name = "Blade Runner 2049" },
        };

        static List<Customer> customers = new List<Customer>()
        {
            new Customer { Id = 1, Name = "Ali Ben Salah" },
            new Customer { Id = 2, Name = "Sara Trabelsi" },
            new Customer { Id = 3, Name = "Mohamed Gharbi" },
        };

        [Route("Movie")]
        [Route("Movie/Index")]
        public IActionResult Index()
        {
            return View(movies);
        }

        public IActionResult Details(int id)
        {
            var movie = movies.FirstOrDefault(m => m.Id == id);
            if (movie == null)
                return NotFound();
            return View(movie);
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

        public IActionResult MovieCustomer(int id)
        {
            var movie = movies.FirstOrDefault(m => m.Id == id);
            if (movie == null)
                return NotFound();
            var vm = new MovieCustomerViewModel
            {
                Movie = movie,
                Customers = customers
            };
            return View(vm);
        }

        public IActionResult CustomerDetails(int id)
        {
            var customer = customers.FirstOrDefault(c => c.Id == id);
            if (customer == null)
                return Content("Client introuvable");
            return Content(customer.Name);
        }
    }
}
