using CinemaApp.Models;
using CinemaApp.Repositories;
using CinemaApp.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CinemaApp.Services
{
    public class RentalService : IRentalService
    {
        private readonly IMovieRepository _movies;
        private readonly IGenericRepository<Rental> _rentals;
        private readonly IGenericRepository<Customer> _customers;
        private readonly UserManager<ApplicationUser> _userManager;

        public RentalService(IMovieRepository movies, IGenericRepository<Rental> rentals, IGenericRepository<Customer> customers, UserManager<ApplicationUser> userManager)
        {
            _movies = movies;
            _rentals = rentals;
            _customers = customers;
            _userManager = userManager;
        }

        private async Task<int?> GetCustomerIdAsync(ApplicationUser user, bool createIfMissing)
        {
            if (user.CustomerId.HasValue && await _customers.Query().AnyAsync(c => c.Id == user.CustomerId.Value))
                return user.CustomerId;
            if (!createIfMissing) return null;

            var customer = new Customer { Name = user.Email ?? user.UserName ?? "client", Email = user.Email, MembershipTypeId = 1 };
            await _customers.AddAsync(customer);
            await _customers.SaveChangesAsync();

            user.CustomerId = customer.Id;
            await _userManager.UpdateAsync(user);
            return customer.Id;
        }

        public async Task<(bool Ok, string? Error)> LouerAsync(string userId, int movieId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return (false, "Utilisateur introuvable");

            var customerId = await GetCustomerIdAsync(user, true);
            return await RentAsync(movieId, customerId!.Value);
        }

        public async Task<bool> RendreAsync(string userId, int rentalId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return false;

            var customerId = await GetCustomerIdAsync(user, false);
            var rental = await _rentals.Query().FirstOrDefaultAsync(r => r.Id == rentalId && r.CustomerId == customerId);
            if (rental == null) return false;

            var movie = await _movies.GetByIdAsync(rental.MovieId);
            _rentals.Remove(rental);
            await _rentals.SaveChangesAsync();

            if (movie != null)
            {
                movie.IsAvailable = true;
                await _movies.SaveChangesAsync();
            }
            return true;
        }

        public async Task<List<RentalViewModel>> GetMyRentalsAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return new List<RentalViewModel>();

            var customerId = await GetCustomerIdAsync(user, false);
            if (customerId == null) return new List<RentalViewModel>();

            return await GetRentalHistoryAsync(customerId.Value);
        }

        public async Task<RentalViewModel?> GetRentalDetailsAsync(int rentalId, string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return null;

            var customerId = await GetCustomerIdAsync(user, false);
            if (customerId == null) return null;

            var rental = await _rentals.Query().AsNoTracking().Include(r => r.Customer)
                .FirstOrDefaultAsync(r => r.Id == rentalId && r.CustomerId == customerId);
            if (rental == null) return null;

            return (await ToViewModelsAsync(new List<Rental> { rental })).First();
        }

        private async Task<(bool Ok, string? Error)> RentAsync(int movieId, int customerId)
        {
            var movie = await _movies.GetByIdAsync(movieId);
            if (movie == null) return (false, "Film introuvable");
            if (!movie.IsAvailable) return (false, "Film indisponible");
            if (!await _customers.Query().AnyAsync(c => c.Id == customerId))
                return (false, "Client introuvable");

            movie.IsAvailable = false;
            try
            {
                await _movies.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return (false, "Film déjà loué par un autre client");
            }

            try
            {
                await _rentals.AddAsync(new Rental { MovieId = movieId, CustomerId = customerId, RentedAt = DateTime.Now });
                await _rentals.SaveChangesAsync();
            }
            catch (Exception)
            {
                movie.IsAvailable = true;
                await _movies.SaveChangesAsync();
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
