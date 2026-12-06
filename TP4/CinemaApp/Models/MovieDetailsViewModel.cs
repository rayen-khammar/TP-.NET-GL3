namespace CinemaApp.Models
{
    public class MovieDetailsViewModel
    {
        public Movie Movie { get; set; } = new Movie();
        public List<Review> Reviews { get; set; } = new List<Review>();
        public double AverageRating { get; set; }
        public bool ReviewsError { get; set; }
        public List<Customer> Customers { get; set; } = new List<Customer>();
    }
}
