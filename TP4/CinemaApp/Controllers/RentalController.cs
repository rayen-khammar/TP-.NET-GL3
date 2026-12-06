using CinemaApp.Models;
using CinemaApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CinemaApp.Controllers
{
    [Authorize]
    public class RentalController : Controller
    {
        private readonly IRentalService _rentals;
        private readonly UserManager<ApplicationUser> _userManager;

        public RentalController(IRentalService rentals, UserManager<ApplicationUser> userManager)
        {
            _rentals = rentals;
            _userManager = userManager;
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index()
            => View(await _rentals.GetAllRentalsAsync());

        [HttpPost("Rental/Louer/{movieId:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Louer(int movieId)
        {
            var userId = _userManager.GetUserId(User)!;
            var result = await _rentals.LouerAsync(userId, movieId);
            if (!result.Ok)
            {
                TempData["RentError"] = result.Error;
                return RedirectToAction("Details", "Movie", new { id = movieId });
            }
            return RedirectToAction(nameof(MesLocations));
        }

        public async Task<IActionResult> MesLocations()
        {
            var userId = _userManager.GetUserId(User)!;
            return View(await _rentals.GetMyRentalsAsync(userId));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Rendre(int id)
        {
            var userId = _userManager.GetUserId(User)!;
            if (!await _rentals.RendreAsync(userId, id)) return NotFound();
            return RedirectToAction(nameof(MesLocations));
        }

        public async Task<IActionResult> Details(int id)
        {
            var userId = _userManager.GetUserId(User)!;
            var rental = await _rentals.GetRentalDetailsAsync(id, userId);
            if (rental == null) return NotFound();
            return View(rental);
        }
    }
}
