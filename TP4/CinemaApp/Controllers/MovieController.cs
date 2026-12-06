using CinemaApp.Data;
using CinemaApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CinemaApp.Controllers
{
    public class MovieController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly ReviewService _reviews;
        private readonly CinemaApp.Services.RentalService _rentalService;

        public MovieController(ApplicationDbContext db, ReviewService reviews, CinemaApp.Services.RentalService rentalService)
        {
            _db = db;
            _reviews = reviews;
            _rentalService = rentalService;
        }

        public async Task<IActionResult> Index(string? sortOrder, int page = 1, int pageSize = 5)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 5;
            if (pageSize > 50) pageSize = 50;

            var query = _db.Movies.Include(m => m.Genre).AsNoTracking();

            query = sortOrder switch
            {
                "name" => query.OrderBy(m => m.Name),
                "name_desc" => query.OrderByDescending(m => m.Name),
                "genre" => query.OrderBy(m => m.Genre!.Name),
                "genre_desc" => query.OrderByDescending(m => m.Genre!.Name),
                _ => query.OrderBy(m => m.Id)
            };

            int total = await query.CountAsync();
            int totalPages = (int)Math.Ceiling(total / (double)pageSize);
            if (totalPages > 0 && page > totalPages) page = totalPages;

            var movies = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

            ViewBag.SortOrder = sortOrder;
            ViewBag.NameSort = sortOrder == "name" ? "name_desc" : "name";
            ViewBag.GenreSort = sortOrder == "genre" ? "genre_desc" : "genre";
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalPages = totalPages;

            return View(movies);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var movie = await _db.Movies.Include(m => m.Genre).AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null) return NotFound();

            var vm = new MovieDetailsViewModel
            {
                Movie = movie,
                Customers = await _rentalService.GetCustomersAsync()
            };

            try
            {
                vm.Reviews = await _reviews.GetByMovieAsync(movie.Id);
                vm.AverageRating = await _reviews.GetAverageAsync(movie.Id);
            }
            catch (Exception)
            {
                vm.ReviewsError = true;
            }

            return View(vm);
        }

        public IActionResult Create()
        {
            ViewData["GenreId"] = new SelectList(_db.Genres, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,GenreId")] Movie movie)
        {
            if (!await _db.Genres.AnyAsync(g => g.Id == movie.GenreId))
                ModelState.AddModelError("GenreId", "Genre invalide");

            if (ModelState.IsValid)
            {
                movie.IsAvailable = true;
                _db.Movies.Add(movie);
                await _db.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["GenreId"] = new SelectList(_db.Genres, "Id", "Name", movie.GenreId);
            return View(movie);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var movie = await _db.Movies.FindAsync(id);
            if (movie == null) return NotFound();

            ViewData["GenreId"] = new SelectList(_db.Genres, "Id", "Name", movie.GenreId);
            return View(movie);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,GenreId")] Movie movie)
        {
            if (id != movie.Id) return NotFound();

            if (!await _db.Genres.AnyAsync(g => g.Id == movie.GenreId))
                ModelState.AddModelError("GenreId", "Genre invalide");

            if (ModelState.IsValid)
            {
                var existing = await _db.Movies.FindAsync(id);
                if (existing == null) return NotFound();

                existing.Name = movie.Name;
                existing.GenreId = movie.GenreId;
                await _db.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["GenreId"] = new SelectList(_db.Genres, "Id", "Name", movie.GenreId);
            return View(movie);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var movie = await _db.Movies.Include(m => m.Genre).AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null) return NotFound();

            return View(movie);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _db.Movies.FindAsync(id);
            if (movie != null)
            {
                _db.Movies.Remove(movie);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
