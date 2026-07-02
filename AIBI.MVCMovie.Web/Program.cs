using AIBI.MVCMovie.Web.Data;
using AIBI.MVCMovie.Web.Entities;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<MovieDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("MovieContext")));

builder.Services.AddControllersWithViews();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<MovieDbContext>();
    db.Database.EnsureCreated();

    
    
    db.Movies.ExecuteDelete();

    if (!db.Movies.Any())
    {
        db.Movies.AddRange(
            new Movie { Title = "The Shawshank Redemption", ReleaseDate = new DateTime(1994, 9, 23), Genre = "Drama", Price = 9.99m },
            new Movie { Title = "The Godfather", ReleaseDate = new DateTime(1972, 3, 24), Genre = "Crime", Price = 12.99m },
            new Movie { Title = "Inception", ReleaseDate = new DateTime(2010, 7, 16), Genre = "Sci-Fi", Price = 14.99m },
            new Movie { Title = "The Dark Knight", ReleaseDate = new DateTime(2008, 7, 18), Genre = "Action", Price = 11.99m },
            new Movie { Title = "Pulp Fiction", ReleaseDate = new DateTime(1994, 10, 14), Genre = "Crime", Price = 10.99m },
            new Movie { Title = "Forrest Gump", ReleaseDate = new DateTime(1994, 7, 6), Genre = "Drama", Price = 8.99m },
            new Movie { Title = "The Matrix", ReleaseDate = new DateTime(1999, 3, 31), Genre = "Sci-Fi", Price = 9.99m },
            new Movie { Title = "Interstellar", ReleaseDate = new DateTime(2014, 11, 7), Genre = "Sci-Fi", Price = 14.99m },
            new Movie { Title = "Gladiator", ReleaseDate = new DateTime(2000, 5, 5), Genre = "Action", Price = 11.99m },
            new Movie { Title = "Spirited Away", ReleaseDate = new DateTime(2001, 7, 20), Genre = "Animation", Price = 13.99m }
        );
        db.SaveChanges();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();
app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Movies}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
