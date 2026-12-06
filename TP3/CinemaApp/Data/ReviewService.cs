using CinemaApp.Models;
using MongoDB.Driver;

namespace CinemaApp.Data
{
    public class ReviewService
    {
        private readonly IMongoCollection<Review> _reviews;

        public ReviewService(IConfiguration config)
        {
            var settings = MongoClientSettings.FromConnectionString(config["MongoDb:ConnectionString"]);
            settings.ServerSelectionTimeout = TimeSpan.FromSeconds(2);
            var client = new MongoClient(settings);
            _reviews = client.GetDatabase(config["MongoDb:Database"]).GetCollection<Review>("reviews");
        }

        public async Task<List<Review>> GetByMovieAsync(int movieId)
            => await _reviews.Find(r => r.MovieId == movieId).SortByDescending(r => r.CreatedAt).ToListAsync();

        public async Task AddAsync(Review review)
            => await _reviews.InsertOneAsync(review);
    }
}
