using CinemaApp.Data;
using CinemaApp.Models;
using CinemaApp.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace CinemaApp.Services
{
    public class RentalService
    {
        private readonly CatalogDbContext _catalog;
        private readonly RentalDbContext _rentals;

        public RentalService(CatalogDbContext catalog, RentalDbContext rentals)
        {
            _catalog = catalog;
            _rentals = rentals;
        }

        public async Task<(bool Ok, string? Error)> RentAsync(int movieId, int customerId)
        {
            var movie = await _catalog.Movies.FindAsync(movieId);
            if (movie == null) return (false, "Film introuvable");
            if (!movie.IsAvailable) return (false, "Film indisponible");
            if (!await _rentals.Customers.AnyAsync(c => c.Id == customerId))
                return (false, "Client introuvable");

            var rental = new Rental { MovieId = movieId, CustomerId = customerId, RentedAt = DateTime.Now };
            _rentals.Rentals.Add(rental);
            await _rentals.SaveChangesAsync();

            try
            {
                movie.IsAvailable = false;
                await _catalog.SaveChangesAsync();
            }
            catch (Exception)
            {
                _rentals.Rentals.Remove(rental);
                await _rentals.SaveChangesAsync();
                return (false, "Erreur, la location a été annulée");
            }
            return (true, null);
        }

        public async Task<bool> ReturnAsync(int rentalId)
        {
            var rental = await _rentals.Rentals.FindAsync(rentalId);
            if (rental == null) return false;

            var movie = await _catalog.Movies.FindAsync(rental.MovieId);
            _rentals.Rentals.Remove(rental);
            await _rentals.SaveChangesAsync();

            if (movie != null)
            {
                movie.IsAvailable = true;
                await _catalog.SaveChangesAsync();
            }
            return true;
        }

        public async Task<List<RentalViewModel>> GetRentalsAsync()
        {
            var rentals = await _rentals.Rentals.AsNoTracking().Include(r => r.Customer)
                .OrderByDescending(r => r.RentedAt).ToListAsync();
            var movies = await _catalog.Movies.AsNoTracking().ToDictionaryAsync(m => m.Id, m => m.Name);

            return rentals.Select(r => new RentalViewModel
            {
                Id = r.Id,
                MovieName = movies.GetValueOrDefault(r.MovieId, "?"),
                CustomerName = r.Customer?.Name ?? "?",
                RentedAt = r.RentedAt
            }).ToList();
        }

        public async Task<List<Customer>> GetCustomersAsync()
            => await _rentals.Customers.AsNoTracking().OrderBy(c => c.Name).ToListAsync();
    }
}
