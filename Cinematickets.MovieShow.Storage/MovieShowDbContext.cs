using System;
using Cinematickets.MovieShow.Domain;
using Microsoft.EntityFrameworkCore;

namespace Cinematickets.MovieShow.Storage;

public class MovieShowDbContext : DbContext
{

    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<CinemaHall> CinemaHalls => Set<CinemaHall>();
    public DbSet<Domain.MovieShow> MovieShows => Set<Domain.MovieShow>();



    private string connectionString = "Server=tcp:cinematickets-sql.database.windows.net,1433;Initial Catalog=Cinematickets;Persist Security Info=False;User ID=cinemaadmin;Password=e!FDSyDjdTDm77F;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";
    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlServer(connectionString);
    }
}
