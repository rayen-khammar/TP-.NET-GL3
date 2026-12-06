using CinemaApp.Data;
using CinemaApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace CinemaApp.Controllers
{
    public class RentalController : Controller
    {
        private readonly ApplicationDbContext _catalog;
        private readonly RentalDbContext _rentals;

        public RentalController(ApplicationDbContext catalog, RentalDbContext rentals)
        {
            _catalog = catalog;
            _rentals = rentals;
        }

        public async Task<IActionResult> Index()
        {
            var rentals = await _rentals.Rentals.AsNoTracking().OrderByDescending(r => r.RentedAt).ToListAsync();
            var customers = await _rentals.Customers.AsNoTracking().ToDictionaryAsync(c => c.Id, c => c.Name);
            var movies = await _catalog.Movies.AsNoTracking().ToDictionaryAsync(m => m.Id, m => m.Name);

            var list = rentals.Select(r => new RentalViewModel
            {
                Id = r.Id,
                MovieName = movies.GetValueOrDefault(r.MovieId, "?"),
                CustomerName = customers.GetValueOrDefault(r.CustomerId, "?"),
                RentedAt = r.RentedAt
            }).ToList();

            return View(list);
        }

        public async Task<IActionResult> Create()
        {
            await FillLists();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int movieId, int customerId)
        {
            var movie = await _catalog.Movies.FindAsync(movieId);
            if (movie == null || !movie.IsAvailable)
                ModelState.AddModelError("", "Film indisponible");
            if (!await _rentals.Customers.AnyAsync(c => c.Id == customerId))
                ModelState.AddModelError("", "Client invalide");

            if (!ModelState.IsValid)
            {
                await FillLists();
                return View();
            }

            _rentals.Rentals.Add(new Rental { MovieId = movieId, CustomerId = customerId, RentedAt = DateTime.Now });
            await _rentals.SaveChangesAsync();

            movie!.IsAvailable = false;
            await _catalog.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Return(int id)
        {
            var rental = await _rentals.Rentals.FindAsync(id);
            if (rental == null) return NotFound();

            var movie = await _catalog.Movies.FindAsync(rental.MovieId);
            _rentals.Rentals.Remove(rental);
            await _rentals.SaveChangesAsync();

            if (movie != null)
            {
                movie.IsAvailable = true;
                await _catalog.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task FillLists()
        {
            ViewData["MovieId"] = new SelectList(await _catalog.Movies.Where(m => m.IsAvailable).AsNoTracking().ToListAsync(), "Id", "Name");
            ViewData["CustomerId"] = new SelectList(await _rentals.Customers.AsNoTracking().ToListAsync(), "Id", "Name");
        }
    }
}
