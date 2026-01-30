using Cinematickets.MovieShow.Domain;
using Microsoft.EntityFrameworkCore;

namespace Cinematickets.MovieShow.Storage;

public class MovieShowDbContext(DbContextOptions<MovieShowDbContext> options)  : DbContext(options)
{
    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<CinemaHall> CinemaHalls => Set<CinemaHall>();
    public DbSet<Domain.MovieShow> MovieShows => Set<Domain.MovieShow>();
    public DbSet<Seat> Seats => Set<Seat>();
    public DbSet<ReservedSeatsMovieShow> ReservedSeatsMovieShows => Set<ReservedSeatsMovieShow>();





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