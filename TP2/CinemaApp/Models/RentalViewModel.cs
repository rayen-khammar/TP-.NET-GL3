namespace CinemaApp.Models
{
    public class RentalViewModel
    {
        public int Id { get; set; }
        public string MovieName { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public DateTime RentedAt { get; set; }
    }
}
