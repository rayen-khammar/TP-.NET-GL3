using CinemaApp.Models;
using CinemaApp.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CinemaApp.Services
{
    public class GenreService : IGenreService
    {
        private readonly IGenericRepository<Genre> _genres;
        private readonly IMovieRepository _movies;

        public GenreService(IGenericRepository<Genre> genres, IMovieRepository movies)
        {
            _genres = genres;
            _movies = movies;
        }

        public async Task<List<Genre>> GetAllAsync()
            => await _genres.Query().AsNoTracking().OrderBy(g => g.Name).ToListAsync();

        public async Task<bool> ExistsAsync(Guid id)
            => await _genres.Query().AnyAsync(g => g.Id == id);

        public async Task CreateAsync(string name)
        {
            await _genres.AddAsync(new Genre { Name = name });
            await _genres.SaveChangesAsync();
        }

        public async Task<bool> CanDeleteGenreAsync(Guid genreId)
            => await _movies.Query().AllAsync(m => m.GenreId != genreId);

        public async Task<bool> DeleteAsync(Guid genreId)
        {
            if (!await CanDeleteGenreAsync(genreId)) return false;

            var genre = await _genres.GetByIdAsync(genreId);
            if (genre == null) return false;

            _genres.Remove(genre);
            await _genres.SaveChangesAsync();
            return true;
        }
    }
}
