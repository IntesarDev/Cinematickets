using Cinematickets.MovieShow.Domain;
using Cinematickets.MovieShow.Storage.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Cinematickets.MovieShow.Storage;

public interface IMovieShowRepository
{
    Task<List<MovieShowStorageContract>> GetAllAsync();
    Task<MovieShowStorageContract?> GetByIdAsync(int id);
    Task<List<MovieShowStorageContract>> GetAllByMovieIdAsync(int movieId);
    Task<int> CreateAsync(MovieShowCreateUpdateStorageContract contract);
    Task UpdateAsync(int id, MovieShowCreateUpdateStorageContract contract);
    Task DeleteAsync(int id);
    Task<bool> CheckMovieExistsAsync(int movieId);
    Task<bool> CheckCinemaHallExistsAsync(int hallId);
    Task<Movie?> GetMovieByIdAsync(int movieId);
    Task<bool> IsOverlappingAsync(int cinemaHallId, DateTime startTime, DateTime endTime, int? excludeShowId = null);

}

public class MovieShowRepository(MovieShowDbContext context) : IMovieShowRepository
{
    public async Task<List<MovieShowStorageContract>> GetAllAsync()
    {
        return await context.MovieShows
            .Include(ms => ms.Movie)
            .Include(ms => ms.CinemaHall)
            .Select(ms => new MovieShowStorageContract(
                ms.Id,
                ms.Movie.Id,
                ms.Movie.Title,
                ms.Movie.Description,
                ms.Movie.DurationInMinutes,
                ms.Movie.PosterUrl,
                ms.CinemaHall.Id,
                ms.CinemaHall.Name,
                ms.StartTime,
                ms.EndTime
            ))
            .ToListAsync();
    }

    public async Task<MovieShowStorageContract?> GetByIdAsync(int id)
    {
        return await context.MovieShows
            .Include(ms => ms.Movie)
            .Include(ms => ms.CinemaHall)
            .Where(ms => ms.Id == id)
            .Select(ms => new MovieShowStorageContract(
                ms.Id,
                ms.Movie.Id,
                ms.Movie.Title,
                ms.Movie.Description,
                ms.Movie.DurationInMinutes,
                ms.Movie.PosterUrl,
                ms.CinemaHall.Id,
                ms.CinemaHall.Name,
                ms.StartTime,
                ms.EndTime
            ))
            .FirstOrDefaultAsync();
    }
    public async Task<List<MovieShowStorageContract>> GetAllByMovieIdAsync(int movieId)
    {
        return await context.MovieShows
            .Include(ms => ms.Movie)
            .Include(ms => ms.CinemaHall)
            .Where(ms => ms.Movie.Id == movieId)
            .Select(ms => new MovieShowStorageContract(
               ms.Id,
               ms.Movie.Id,
               ms.Movie.Title,
               ms.Movie.Description,
               ms.Movie.DurationInMinutes,
               ms.Movie.PosterUrl,
               ms.CinemaHall.Id,
               ms.CinemaHall.Name,
               ms.StartTime,
               ms.EndTime
            ))
            .ToListAsync();
    }


    public async Task<int> CreateAsync(MovieShowCreateUpdateStorageContract contract)
    {
        var movieShow = new Domain.MovieShow
        {
            Movie = context.Movies.Local.FirstOrDefault(m => m.Id == contract.MovieId)
                ?? context.Movies.Attach(new Movie { Id = contract.MovieId }).Entity,
            CinemaHall = context.CinemaHalls.Local.FirstOrDefault(h => h.Id == contract.CinemaHallId)
                ?? context.CinemaHalls.Attach(new CinemaHall { Id = contract.CinemaHallId }).Entity,
            StartTime = contract.StartTime,
            EndTime = contract.EndTime
        };

        context.MovieShows.Add(movieShow);
        await context.SaveChangesAsync();

        return movieShow.Id;
    }
    public async Task<Movie?> GetMovieByIdAsync(int movieId)
    {
        return await context.Movies.FirstOrDefaultAsync(m => m.Id == movieId);
    }


    public async Task UpdateAsync(int id, MovieShowCreateUpdateStorageContract contract)
    {
        var movieShow = await context.MovieShows
            .Include(ms => ms.Movie)
            .Include(ms => ms.CinemaHall)
            .FirstOrDefaultAsync(ms => ms.Id == id)
            ?? throw new Exception("The movie show does not exist.");

        movieShow.Movie = context.Movies.Local.FirstOrDefault(m => m.Id == contract.MovieId)
            ?? context.Movies.Attach(new Movie { Id = contract.MovieId }).Entity;

        movieShow.CinemaHall = context.CinemaHalls.Local.FirstOrDefault(h => h.Id == contract.CinemaHallId)
            ?? context.CinemaHalls.Attach(new CinemaHall { Id = contract.CinemaHallId }).Entity;

        movieShow.StartTime = contract.StartTime;
        movieShow.EndTime = contract.EndTime;

        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var movieShow = await context.MovieShows.FindAsync(id);
        if (movieShow is null)
            throw new Exception("The movie show does not exist.");

        context.MovieShows.Remove(movieShow);
        await context.SaveChangesAsync();
    }

    public async Task<bool> CheckMovieExistsAsync(int movieId)
    {
        return await context.Movies.AnyAsync(m => m.Id == movieId);
    }

    public async Task<bool> CheckCinemaHallExistsAsync(int hallId)
    {
        return await context.CinemaHalls.AnyAsync(h => h.Id == hallId);
    }
    public async Task<bool> IsOverlappingAsync(int cinemaHallId, DateTime startTime, DateTime endTime, int? excludeShowId = null)
    {
        return await context.MovieShows
            .Where(ms => ms.CinemaHall.Id == cinemaHallId && (excludeShowId == null || ms.Id != excludeShowId))
            .AnyAsync(ms =>
                (startTime < ms.EndTime) && (endTime > ms.StartTime)
            );
    }

}
