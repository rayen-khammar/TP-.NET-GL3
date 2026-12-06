using CinemaApp.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaApp.Data
{
    public class RentalDbContext : DbContext
    {
        public RentalDbContext(DbContextOptions<RentalDbContext> options) : base(options) { }

        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<Rental> Rentals => Set<Rental>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("rental");

            modelBuilder.Entity<Customer>().HasData(
                new Customer { Id = 1, Name = "Ali Ben Salah" },
                new Customer { Id = 2, Name = "Sara Trabelsi" },
                new Customer { Id = 3, Name = "Mohamed Gharbi" });
        }
    }
}
