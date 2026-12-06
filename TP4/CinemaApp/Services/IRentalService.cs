using CinemaApp.ViewModels;

namespace CinemaApp.Services
{
    public interface IRentalService
    {
        Task<(bool Ok, string? Error)> LouerAsync(string userId, int movieId);
        Task<bool> RendreAsync(string userId, int rentalId);
        Task<List<RentalViewModel>> GetMyRentalsAsync(string userId);
        Task<RentalViewModel?> GetRentalDetailsAsync(int rentalId, string userId);
        Task<List<RentalViewModel>> GetAllRentalsAsync();
        Task<List<RentalViewModel>> GetRentalHistoryAsync(int customerId);
        Task<List<RentalViewModel>> GetLastRentalsAsync(int customerId, int n);
        Task<List<MostRentedVm>> GetMostRentedMoviesAsync(int top);
        Task<List<MovieListItemVm>> GetNeverRentedMoviesAsync();
        Task<double> GetAverageRentalsPerCustomerAsync();
    }
}
