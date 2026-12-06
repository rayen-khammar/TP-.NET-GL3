using CinemaApp.Models;
using CinemaApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CinemaApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class GenreController : Controller
    {
        private readonly IGenreService _genres;

        public GenreController(IGenreService genres) => _genres = genres;

        [AllowAnonymous]
        public async Task<IActionResult> Index()
            => View(await _genres.GetAllAsync());

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name")] Genre genre)
        {
            if (!ModelState.IsValid) return View(genre);

            await _genres.CreateAsync(genre.Name);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            if (!await _genres.DeleteAsync(id))
                TempData["Error"] = "Impossible de supprimer : ce genre contient des films";
            return RedirectToAction(nameof(Index));
        }
    }
}
