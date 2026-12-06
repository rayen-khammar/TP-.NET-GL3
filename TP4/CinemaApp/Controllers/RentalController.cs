using CinemaApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace CinemaApp.Controllers
{
    public class RentalController : Controller
    {
        private readonly RentalService _service;

        public RentalController(RentalService service) => _service = service;

        public async Task<IActionResult> Index()
        {
            return View(await _service.GetRentalsAsync());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Rent(int movieId, int customerId)
        {
            var result = await _service.RentAsync(movieId, customerId);
            if (!result.Ok)
            {
                TempData["RentError"] = result.Error;
                return RedirectToAction("Details", "Movie", new { id = movieId });
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Return(int id)
        {
            if (!await _service.ReturnAsync(id)) return NotFound();
            return RedirectToAction(nameof(Index));
        }
    }
}
