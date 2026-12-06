using CinemaApp.Models;
using CinemaApp.Repositories;
using CinemaApp.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace CinemaApp.Services
{
    public class MovieService : IMovieService
    {
        private readonly IMovieRepository _movies;
        private readonly IGenericRepository<Genre> _genres;
        private readonly IReviewRepository _reviews;

        public MovieService(IMovieRepository movies, IGenericRepository<Genre> genres, IReviewRepository reviews)
        {
            _movies = movies;
            _genres = genres;
            _reviews = reviews;
        }

        public async Task<List<MovieListItemVm>> GetByGenreNameAsync(string genreName)
            => await _movies.Query().AsNoTracking()
                .Where(m => m.Genre!.Name == genreName)
                .Select(m => new MovieListItemVm { Id = m.Id, Name = m.Name, GenreName = m.Genre!.Name, IsAvailable = m.IsAvailable })
                .ToListAsync();

        public async Task<List<Movie>> GetAllOrderedAsync()
            => await _movies.QueryWithGenre().AsNoTracking()
                .OrderBy(m => m.Name)
                .ThenBy(m => m.Genre!.Name)
                .ToListAsync();

        public async Task<List<Movie>> GetByGenreIdAsync(Guid genreId)
            => await _movies.GetByGenreAsync(genreId);

        private IQueryable<Movie> AvailableByGenre(Guid genreId, string? sortOrder)
            => Sort(_movies.Query().AsNoTracking().Where(m => m.IsAvailable && m.GenreId == genreId), sortOrder);

        public async Task<PagedResult<MovieListItemVm>> GetAvailableByGenrePagedAsync(Guid genreId, string? sortOrder, int page, int pageSize)
        {
            var query = AvailableByGenre(genreId, sortOrder);
            var total = await query.CountAsync();
            var items = await query.Skip((page - 1) * pageSize).Take(pageSize)
                .Select(m => new MovieListItemVm { Id = m.Id, Name = m.Name, GenreName = m.Genre!.Name, IsAvailable = m.IsAvailable })
                .ToListAsync();
            return new PagedResult<MovieListItemVm> { Items = items, Page = page, PageSize = pageSize, TotalCount = total };
        }

        public string GetAvailableByGenreSql(Guid genreId, string? sortOrder, int page, int pageSize)
            => AvailableByGenre(genreId, sortOrder).Skip((page - 1) * pageSize).Take(pageSize).ToQueryString();

        public async Task<(string Sql, int Loaded, int Kept)> GetAvailableByGenreToListTooEarlyAsync(Guid genreId, string? sortOrder, int page, int pageSize)
        {
            var sql = _movies.Query().AsNoTracking().ToQueryString();
            var all = await _movies.Query().AsNoTracking().ToListAsync();
            var kept = all.Where(m => m.IsAvailable && m.GenreId == genreId)
                .OrderBy(m => m.Name)
                .Skip((page - 1) * pageSize).Take(pageSize)
                .ToList();
            return (sql, all.Count, kept.Count);
        }

        public async Task<List<MovieListItemVm>> GetMovieListAsync()
            => await _movies.Query().AsNoTracking()
                .Select(m => new MovieListItemVm { Id = m.Id, Name = m.Name, GenreName = m.Genre!.Name, IsAvailable = m.IsAvailable })
                .ToListAsync();

        public async Task<List<GenreCountVm>> GetMovieCountByGenreAsync()
        {
            var counts = await _movies.Query().AsNoTracking()
                .GroupBy(m => m.GenreId)
                .Select(g => new { GenreId = g.Key, N = g.Count() })
                .ToListAsync();
            var genres = await _genres.Query().AsNoTracking().ToListAsync();

            return genres
                .Select(g => new GenreCountVm { GenreName = g.Name, Count = counts.FirstOrDefault(c => c.GenreId == g.Id)?.N ?? 0 })
                .OrderByDescending(x => x.Count)
                .ToList();
        }

        private IQueryable<Movie> BuildSearch(string? keyword, Guid? genreId, bool onlyAvailable)
        {
            var query = _movies.Query().AsNoTracking();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                var k = keyword.Trim().ToLower();
                query = query.Where(m => m.Name.ToLower().Contains(k));
            }
            if (genreId.HasValue)
                query = query.Where(m => m.GenreId == genreId.Value);
            if (onlyAvailable)
                query = query.Where(m => m.IsAvailable);

            return query;
        }

        private static IQueryable<Movie> Sort(IQueryable<Movie> query, string? sortOrder)
            => sortOrder switch
            {
                "name" => query.OrderBy(m => m.Name),
                "name_desc" => query.OrderByDescending(m => m.Name),
                "genre" => query.OrderBy(m => m.Genre!.Name).ThenBy(m => m.Name),
                "genre_desc" => query.OrderByDescending(m => m.Genre!.Name).ThenBy(m => m.Name),
                _ => query.OrderBy(m => m.Id)
            };

        public async Task<List<MovieListItemVm>> SearchAsync(string? keyword, Guid? genreId, bool onlyAvailable)
            => await BuildSearch(keyword, genreId, onlyAvailable)
                .Select(m => new MovieListItemVm { Id = m.Id, Name = m.Name, GenreName = m.Genre!.Name, IsAvailable = m.IsAvailable })
                .ToListAsync();

        public async Task<PagedResult<MovieListItemVm>> GetPagedAsync(string? keyword, Guid? genreId, bool onlyAvailable, string? sortOrder, int page, int pageSize)
        {
            if (pageSize < 1) pageSize = 5;
            if (pageSize > 50) pageSize = 50;

            var query = Sort(BuildSearch(keyword, genreId, onlyAvailable), sortOrder);
            var total = await query.CountAsync();

            var totalPages = (int)Math.Ceiling(total / (double)pageSize);
            if (page > totalPages) page = totalPages;
            if (page < 1) page = 1;

            var items = await query.Skip((page - 1) * pageSize).Take(pageSize)
                .Select(m => new MovieListItemVm { Id = m.Id, Name = m.Name, GenreName = m.Genre!.Name, IsAvailable = m.IsAvailable })
                .ToListAsync();

            return new PagedResult<MovieListItemVm> { Items = items, Page = page, PageSize = pageSize, TotalCount = total };
        }

        public async Task<MovieDetailsViewModel?> GetDetailsAsync(int id)
        {
            var movie = await _movies.QueryWithGenre().AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
            if (movie == null) return null;

            var vm = new MovieDetailsViewModel { Movie = movie };
            try
            {
                vm.Reviews = await _reviews.GetByMovieAsync(id);
                vm.AverageRating = await _reviews.GetAverageAsync(id);
            }
            catch (Exception)
            {
                vm.ReviewsError = true;
            }
            return vm;
        }

        public async Task<Movie?> GetByIdAsync(int id)
            => await _movies.Query().AsNoTracking().Include(m => m.Genre).FirstOrDefaultAsync(m => m.Id == id);

        public async Task CreateAsync(Movie movie)
        {
            movie.IsAvailable = true;
            await _movies.AddAsync(movie);
            await _movies.SaveChangesAsync();
        }

        public async Task<bool> UpdateAsync(int id, string name, Guid genreId)
        {
            var movie = await _movies.GetByIdAsync(id);
            if (movie == null) return false;

            movie.Name = name;
            movie.GenreId = genreId;
            await _movies.SaveChangesAsync();
            return true;
        }

        public async Task DeleteAsync(int id)
        {
            var movie = await _movies.GetByIdAsync(id);
            if (movie == null) return;

            _movies.Remove(movie);
            await _movies.SaveChangesAsync();
        }

        public async Task AddReviewAsync(Review review)
            => await _reviews.AddAsync(review);
    }
}
