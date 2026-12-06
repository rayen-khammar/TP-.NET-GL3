using CinemaApp.Data;
using CinemaApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace CinemaApp.Controllers
{
    public class ReviewController : Controller
    {
        private readonly ReviewService _reviews;

        public ReviewController(ReviewService reviews) => _reviews = reviews;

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
                await _reviews.AddAsync(review);
            }
            return RedirectToAction("Details", "Movie", new { id = movieId });
        }
    }
}
