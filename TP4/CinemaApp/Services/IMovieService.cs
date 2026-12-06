using CinemaApp.Models;
using CinemaApp.ViewModels;

namespace CinemaApp.Services
{
    public interface IMovieService
    {
        Task<List<MovieListItemVm>> GetByGenreNameAsync(string genreName);
        Task<List<Movie>> GetAllOrderedAsync();
        Task<List<Movie>> GetByGenreIdAsync(Guid genreId);
        Task<PagedResult<MovieListItemVm>> GetAvailableByGenrePagedAsync(Guid genreId, string? sortOrder, int page, int pageSize);
        string GetAvailableByGenreSql(Guid genreId, string? sortOrder, int page, int pageSize);
        Task<(string Sql, int Loaded, int Kept)> GetAvailableByGenreToListTooEarlyAsync(Guid genreId, string? sortOrder, int page, int pageSize);

        Task<List<MovieListItemVm>> GetMovieListAsync();
        Task<List<GenreCountVm>> GetMovieCountByGenreAsync();
        Task<List<MovieListItemVm>> SearchAsync(string? keyword, Guid? genreId, bool onlyAvailable);
        Task<PagedResult<MovieListItemVm>> GetPagedAsync(string? keyword, Guid? genreId, bool onlyAvailable, string? sortOrder, int page, int pageSize);

        Task<MovieDetailsViewModel?> GetDetailsAsync(int id);
        Task<Movie?> GetByIdAsync(int id);
        Task CreateAsync(Movie movie);
        Task<bool> UpdateAsync(int id, string name, Guid genreId);
        Task DeleteAsync(int id);
        Task AddReviewAsync(Review review);
    }
}
