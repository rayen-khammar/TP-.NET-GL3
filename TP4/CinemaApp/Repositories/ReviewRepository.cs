using CinemaApp.Models;
using MongoDB.Bson;
using MongoDB.Driver;

namespace CinemaApp.Repositories
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly IMongoCollection<Review> _reviews;

        public ReviewRepository(IConfiguration config)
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

        public async Task<double> GetAverageAsync(int movieId)
        {
            var result = await _reviews.Aggregate()
                .Match(r => r.MovieId == movieId)
                .Group(new BsonDocument { { "_id", "$MovieId" }, { "avg", new BsonDocument("$avg", "$Rating") } })
                .FirstOrDefaultAsync();
            return result == null ? 0 : result["avg"].ToDouble();
        }
    }
}
