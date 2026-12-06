using CinemaApp.Models;
using CinemaApp.Repositories;
using CinemaApp.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace CinemaApp.Services
{
    public class RentalService : IRentalService
    {
        private readonly IMovieRepository _movies;
        private readonly IGenericRepository<Rental> _rentals;
        private readonly IGenericRepository<Customer> _customers;

        public RentalService(IMovieRepository movies, IGenericRepository<Rental> rentals, IGenericRepository<Customer> customers)
        {
            _movies = movies;
            _rentals = rentals;
            _customers = customers;
        }

        public async Task<(bool Ok, string? Error)> RentAsync(int movieId, int customerId)
        {
            var movie = await _movies.GetByIdAsync(movieId);
            if (movie == null) return (false, "Film introuvable");
            if (!movie.IsAvailable) return (false, "Film indisponible");
            if (!await _customers.Query().AnyAsync(c => c.Id == customerId))
                return (false, "Client introuvable");

            var rental = new Rental { MovieId = movieId, CustomerId = customerId, RentedAt = DateTime.Now };
            await _rentals.AddAsync(rental);
            await _rentals.SaveChangesAsync();

            try
            {
                movie.IsAvailable = false;
                await _movies.SaveChangesAsync();
            }
            catch (Exception)
            {
                _rentals.Remove(rental);
                await _rentals.SaveChangesAsync();
                return (false, "Erreur, la location a été annulée");
            }
            return (true, null);
        }

        private async Task<Dictionary<int, string>> TitlesAsync(List<int> movieIds)
            => await _movies.Query().AsNoTracking()
                .Where(m => movieIds.Contains(m.Id))
                .ToDictionaryAsync(m => m.Id, m => m.Name);

        private async Task<List<RentalViewModel>> ToViewModelsAsync(List<Rental> rentals)
        {
            var titles = await TitlesAsync(rentals.Select(r => r.MovieId).Distinct().ToList());
            return rentals.Select(r => new RentalViewModel
            {
                Id = r.Id,
                MovieName = titles.GetValueOrDefault(r.MovieId, "?"),
                CustomerName = r.Customer?.Name ?? "",
                RentedAt = r.RentedAt
            }).ToList();
        }

        public async Task<List<RentalViewModel>> GetAllRentalsAsync()
        {
            var rentals = await _rentals.Query().AsNoTracking().Include(r => r.Customer)
                .OrderByDescending(r => r.RentedAt).ToListAsync();
            return await ToViewModelsAsync(rentals);
        }

        public async Task<List<RentalViewModel>> GetRentalHistoryAsync(int customerId)
        {
            var rentals = await _rentals.Query().AsNoTracking().Include(r => r.Customer)
                .Where(r => r.CustomerId == customerId)
                .OrderByDescending(r => r.RentedAt).ToListAsync();
            return await ToViewModelsAsync(rentals);
        }

        public async Task<List<RentalViewModel>> GetLastRentalsAsync(int customerId, int n)
        {
            var rentals = await _rentals.Query().AsNoTracking().Include(r => r.Customer)
                .Where(r => r.CustomerId == customerId)
                .OrderByDescending(r => r.RentedAt)
                .Take(n)
                .ToListAsync();
            return await ToViewModelsAsync(rentals);
        }

        public async Task<List<MostRentedVm>> GetMostRentedMoviesAsync(int top)
        {
            var grouped = await _rentals.Query().AsNoTracking()
                .GroupBy(r => r.MovieId)
                .Select(g => new { MovieId = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(top)
                .ToListAsync();

            var titles = await TitlesAsync(grouped.Select(x => x.MovieId).ToList());
            return grouped.Select(x => new MostRentedVm
            {
                MovieId = x.MovieId,
                Title = titles.GetValueOrDefault(x.MovieId, "?"),
                Count = x.Count
            }).ToList();
        }

        public async Task<List<MovieListItemVm>> GetNeverRentedMoviesAsync()
        {
            var rentedIds = await _rentals.Query().AsNoTracking()
                .Select(r => r.MovieId).Distinct().ToListAsync();

            return await _movies.Query().AsNoTracking()
                .Where(m => !rentedIds.Contains(m.Id))
                .Select(m => new MovieListItemVm { Id = m.Id, Name = m.Name, GenreName = m.Genre!.Name, IsAvailable = m.IsAvailable })
                .ToListAsync();
        }

        public async Task<double> GetAverageRentalsPerCustomerAsync()
            => await _customers.Query().AsNoTracking()
                .Select(c => (double?)c.Rentals.Count)
                .AverageAsync() ?? 0;
    }
}
