using System;
using Cinematickets.MovieShow.Storage.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Cinematickets.MovieShow.Storage;

public interface IMovieShowRepository
{
    Task<List<MovieShowStorageContract>> GetAllAsync();
    Task<MovieShowStorageContract?> GetByIdAsync(int id);

}
public class MovieShowRepository : IMovieShowRepository
{
    private readonly MovieShowDbContext _dbContext;

    public MovieShowRepository(MovieShowDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<MovieShowStorageContract>> GetAllAsync()
    {
        return await _dbContext.MovieShows
            .Include(ms => ms.Movie)
            .Include(ms => ms.CinemaHall)
            .Select(ms => new MovieShowStorageContract(
                ms.Id,
                ms.Movie.Title,
                ms.Movie.Description,
                ms.Movie.DurationInMinutes,
                ms.Movie.PosterUrl,
                ms.CinemaHall.Name,
                ms.StartTime,
                ms.EndTime
            ))
            .ToListAsync();
    }

    public async Task<MovieShowStorageContract?> GetByIdAsync(int id)
    {
        return await _dbContext.MovieShows
            .Include(ms => ms.Movie)
            .Include(ms => ms.CinemaHall)
            .Where(ms => ms.Id == id)
            .Select(ms => new MovieShowStorageContract(
                ms.Id,
                ms.Movie.Title,
                ms.Movie.Description,
                ms.Movie.DurationInMinutes,
                ms.Movie.PosterUrl,
                ms.CinemaHall.Name,
                ms.StartTime,
                ms.EndTime
            ))
            .FirstOrDefaultAsync();
    }
}
