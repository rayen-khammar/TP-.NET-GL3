using CinemaApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace CinemaApp.Controllers
{
    public class RentalController : Controller
    {
        private readonly IRentalService _rentals;

        public RentalController(IRentalService rentals) => _rentals = rentals;

        public async Task<IActionResult> Index()
            => View(await _rentals.GetAllRentalsAsync());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Rent(int movieId, int customerId)
        {
            var result = await _rentals.RentAsync(movieId, customerId);
            if (!result.Ok)
            {
                TempData["RentError"] = result.Error;
                return RedirectToAction("Details", "Movie", new { id = movieId });
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
