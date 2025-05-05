using Cinematickets.MovieShow.Domain;
using Microsoft.EntityFrameworkCore;

namespace Cinematickets.MovieShow.Storage;

public class MovieShowDbContext : DbContext
{
    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<CinemaHall> CinemaHalls => Set<CinemaHall>();
    public DbSet<Domain.MovieShow> MovieShows => Set<Domain.MovieShow>();
    public DbSet<Seat> Seats => Set<Seat>();
    public DbSet<ReservedSeatsMovieShow> ReservedSeatsMovieShows => Set<ReservedSeatsMovieShow>();


    private string connectionString = "Server=tcp:cinematickets-sql.database.windows.net,1433;Initial Catalog=Cinematickets;Persist Security Info=False;User ID=cinemaadmin;Password=e!FDSyDjdTDm77F;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";
    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlServer(connectionString);
    }




    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ReservedSeatsMovieShow>()
            .HasOne(r => r.MovieShow)
            .WithMany() // أو .WithMany(ms => ms.ReservedSeats) إذا عندج قائمة
            .HasForeignKey(r => r.MovieShowId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ReservedSeatsMovieShow>()
            .HasOne(r => r.Seat)
            .WithMany()
            .HasForeignKey(r => r.SeatId)
            .OnDelete(DeleteBehavior.Restrict); // هنا منعنا الكاسكايد الثاني
    }

}
