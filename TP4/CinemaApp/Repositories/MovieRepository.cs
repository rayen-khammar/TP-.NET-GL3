using CinemaApp.Data;
using CinemaApp.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaApp.Repositories
{
    public class MovieRepository : GenericRepository<Movie, CatalogDbContext>, IMovieRepository
    {
        public MovieRepository(CatalogDbContext context) : base(context) { }

        public async Task<List<Movie>> GetByGenreAsync(Guid genreId)
            => await _set.Include(m => m.Genre).Where(m => m.GenreId == genreId).ToListAsync();

        public async Task<List<Movie>> GetAvailableAsync()
            => await _set.Include(m => m.Genre).Where(m => m.IsAvailable).ToListAsync();

        public IQueryable<Movie> QueryWithGenre() => _set.Include(m => m.Genre);
    }
}
