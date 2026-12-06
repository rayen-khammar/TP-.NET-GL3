using CinemaApp.ViewModels;

namespace CinemaApp.Services
{
    public interface IRentalService
    {
        Task<(bool Ok, string? Error)> RentAsync(int movieId, int customerId);
        Task<List<RentalViewModel>> GetAllRentalsAsync();
        Task<List<RentalViewModel>> GetRentalHistoryAsync(int customerId);
        Task<List<RentalViewModel>> GetLastRentalsAsync(int customerId, int n);
        Task<List<MostRentedVm>> GetMostRentedMoviesAsync(int top);
        Task<List<MovieListItemVm>> GetNeverRentedMoviesAsync();
        Task<double> GetAverageRentalsPerCustomerAsync();
    }
}
