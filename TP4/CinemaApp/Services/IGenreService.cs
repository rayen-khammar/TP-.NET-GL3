using CinemaApp.Models;

namespace CinemaApp.Services
{
    public interface IGenreService
    {
        Task<List<Genre>> GetAllAsync();
        Task<bool> ExistsAsync(Guid id);
        Task CreateAsync(string name);
        Task<bool> CanDeleteGenreAsync(Guid genreId);
        Task<bool> DeleteAsync(Guid genreId);
    }
}
