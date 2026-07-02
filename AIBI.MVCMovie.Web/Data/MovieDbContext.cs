using AIBI.MVCMovie.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AIBI.MVCMovie.Web.Data;

public class MovieDbContext(DbContextOptions<MovieDbContext> options) :
    DbContext(options)
{
    public DbSet<Movie> Movies => Set<Movie>();
}
