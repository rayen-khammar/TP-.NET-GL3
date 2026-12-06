using CinemaApp.Models;
using CinemaApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CinemaApp.Controllers
{
    [Authorize]
    public class ReviewController : Controller
    {
        private readonly IMovieService _movies;

        public ReviewController(IMovieService movies) => _movies = movies;

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int movieId, int rating, string? comment, string? tags, bool spoiler, string? language)
        {
            if (rating >= 1 && rating <= 5)
            {
                var review = new Review
                {
                    MovieId = movieId,
                    Rating = rating,
                    Comment = comment ?? string.Empty,
                    Tags = (tags ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList(),
                    Spoiler = spoiler ? true : null,
                    Language = string.IsNullOrWhiteSpace(language) ? null : language.Trim()
                };
                await _movies.AddReviewAsync(review);
            }
            return RedirectToAction("Details", "Movie", new { id = movieId });
        }
    }
}
