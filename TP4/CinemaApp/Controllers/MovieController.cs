using CinemaApp.Models;
using CinemaApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CinemaApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class MovieController : Controller
    {
        private readonly IMovieService _movies;
        private readonly IGenreService _genres;

        public MovieController(IMovieService movies, IGenreService genres)
        {
            _movies = movies;
            _genres = genres;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index(string? keyword, Guid? genreId, bool onlyAvailable, string? sortOrder, int page = 1, int pageSize = 5)
        {
            var result = await _movies.GetPagedAsync(keyword, genreId, onlyAvailable, sortOrder, page, pageSize);

            ViewBag.Genres = new SelectList(await _genres.GetAllAsync(), "Id", "Name", genreId);
            ViewBag.Keyword = keyword;
            ViewBag.GenreId = genreId;
            ViewBag.OnlyAvailable = onlyAvailable;
            ViewBag.SortOrder = sortOrder;
            ViewBag.NameSort = sortOrder == "name" ? "name_desc" : "name";
            ViewBag.GenreSort = sortOrder == "genre" ? "genre_desc" : "genre";

            return View(result);
        }

        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var vm = await _movies.GetDetailsAsync(id.Value);
            if (vm == null) return NotFound();

            return View(vm);
        }

        public async Task<IActionResult> Create()
        {
            await FillGenres();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,GenreId")] Movie movie)
        {
            if (!await _genres.ExistsAsync(movie.GenreId))
                ModelState.AddModelError("GenreId", "Genre invalide");

            if (ModelState.IsValid)
            {
                await _movies.CreateAsync(movie);
                return RedirectToAction(nameof(Index));
            }
            await FillGenres(movie.GenreId);
            return View(movie);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var movie = await _movies.GetByIdAsync(id.Value);
            if (movie == null) return NotFound();

            await FillGenres(movie.GenreId);
            return View(movie);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,GenreId")] Movie movie)
        {
            if (id != movie.Id) return NotFound();

            if (!await _genres.ExistsAsync(movie.GenreId))
                ModelState.AddModelError("GenreId", "Genre invalide");

            if (ModelState.IsValid)
            {
                if (!await _movies.UpdateAsync(id, movie.Name, movie.GenreId)) return NotFound();
                return RedirectToAction(nameof(Index));
            }
            await FillGenres(movie.GenreId);
            return View(movie);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var movie = await _movies.GetByIdAsync(id.Value);
            if (movie == null) return NotFound();

            return View(movie);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _movies.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        private async Task FillGenres(Guid? selected = null)
        {
            ViewData["GenreId"] = new SelectList(await _genres.GetAllAsync(), "Id", "Name", selected);
        }
    }
}
