using CinemaApp.Services;
using CinemaApp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CinemaApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class StatsController : Controller
    {
        private readonly IMovieService _movies;
        private readonly IRentalService _rentals;
        private readonly IGenreService _genres;

        public StatsController(IMovieService movies, IRentalService rentals, IGenreService genres)
        {
            _movies = movies;
            _rentals = rentals;
            _genres = genres;
        }

        public async Task<IActionResult> Index()
        {
            var genre = (await _genres.GetAllAsync()).First();
            var tooEarly = await _movies.GetAvailableByGenreToListTooEarlyAsync(genre.Id, "name", 1, 5);

            var vm = new StatsViewModel
            {
                MovieList = await _movies.GetMovieListAsync(),
                CountByGenre = await _movies.GetMovieCountByGenreAsync(),
                MostRented = await _rentals.GetMostRentedMoviesAsync(3),
                NeverRented = await _rentals.GetNeverRentedMoviesAsync(),
                AverageRentals = await _rentals.GetAverageRentalsPerCustomerAsync(),
                GenreName = genre.Name,
                SqlPaged = _movies.GetAvailableByGenreSql(genre.Id, "name", 1, 5),
                SqlTooEarly = tooEarly.Sql,
                TooEarlyLoaded = tooEarly.Loaded,
                TooEarlyKept = tooEarly.Kept
            };
            return View(vm);
        }
    }
}
