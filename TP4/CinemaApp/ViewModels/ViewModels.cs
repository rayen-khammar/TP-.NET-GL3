using CinemaApp.Models;

namespace CinemaApp.ViewModels
{
    public class PagedResult<T>
    {
        public List<T> Items { get; set; } = new List<T>();
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages => PageSize == 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
    }

    public class MovieListItemVm
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string GenreName { get; set; } = "";
        public bool IsAvailable { get; set; }
    }

    public class MovieDetailsViewModel
    {
        public Movie Movie { get; set; } = new Movie();
        public List<Review> Reviews { get; set; } = new List<Review>();
        public double AverageRating { get; set; }
        public bool ReviewsError { get; set; }
    }

    public class GenreCountVm
    {
        public string GenreName { get; set; } = "";
        public int Count { get; set; }
    }

    public class MostRentedVm
    {
        public int MovieId { get; set; }
        public string Title { get; set; } = "";
        public int Count { get; set; }
    }

    public class RentalViewModel
    {
        public int Id { get; set; }
        public string MovieName { get; set; } = "";
        public string CustomerName { get; set; } = "";
        public DateTime RentedAt { get; set; }
    }

    public class StatsViewModel
    {
        public List<MovieListItemVm> MovieList { get; set; } = new List<MovieListItemVm>();
        public List<GenreCountVm> CountByGenre { get; set; } = new List<GenreCountVm>();
        public List<MostRentedVm> MostRented { get; set; } = new List<MostRentedVm>();
        public List<MovieListItemVm> NeverRented { get; set; } = new List<MovieListItemVm>();
        public double AverageRentals { get; set; }
        public string GenreName { get; set; } = "";
        public string SqlPaged { get; set; } = "";
        public string SqlTooEarly { get; set; } = "";
        public int TooEarlyLoaded { get; set; }
        public int TooEarlyKept { get; set; }
    }

    public class CustomerListItem
    {
        public string Name { get; set; } = "";
        public string? Email { get; set; }
        public string MembershipName { get; set; } = "";
        public int DiscountPercent { get; set; }
    }
}
