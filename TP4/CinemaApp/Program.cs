using CinemaApp.Data;
using CinemaApp.Models;
using CinemaApp.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<CatalogDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<CinemaApp.Services.IMovieService, CinemaApp.Services.MovieService>();
builder.Services.AddScoped<CinemaApp.Services.IGenreService, CinemaApp.Services.GenreService>();
builder.Services.AddScoped<CinemaApp.Services.IRentalService, CinemaApp.Services.RentalService>();
builder.Services.AddScoped<CinemaApp.Services.ICustomerService, CinemaApp.Services.CustomerService>();

builder.Services.AddDbContext<RentalDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection2")));

builder.Services.AddScoped<IGenericRepository<Genre>, GenericRepository<Genre, CatalogDbContext>>();
builder.Services.AddScoped<IGenericRepository<Movie>, GenericRepository<Movie, CatalogDbContext>>();
builder.Services.AddScoped<IMovieRepository, MovieRepository>();
builder.Services.AddScoped<IGenericRepository<Customer>, GenericRepository<Customer, RentalDbContext>>();
builder.Services.AddScoped<IGenericRepository<Rental>, GenericRepository<Rental, RentalDbContext>>();
builder.Services.AddScoped<IGenericRepository<MembershipType>, GenericRepository<MembershipType, RentalDbContext>>();
builder.Services.AddSingleton<IReviewRepository, ReviewRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
