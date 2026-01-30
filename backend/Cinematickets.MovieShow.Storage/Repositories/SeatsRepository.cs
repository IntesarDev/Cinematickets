using Cinematickets.MovieShow.Storage.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Cinematickets.MovieShow.Storage.Repositories;

public interface ISeatsRepository
{
    Task<List<ASeatStorage>?> GetSeatsWithAvailabilityAsync(int movieShowId);
}
public class SeatsRepository(MovieShowDbContext dbContext) : ISeatsRepository
{
    public async Task<List<ASeatStorage>?> GetSeatsWithAvailabilityAsync(int movieShowId)
    {
        int hallId = await dbContext.MovieShows
            .Where(ms => ms.Id == movieShowId)
            .Select(ms => ms.CinemaHall.Id)
            .FirstOrDefaultAsync();

        if (hallId == 0)
            return null; // العرض مو موجود

        List<int> reservedSeatIds = await dbContext.ReservedSeatsMovieShows
            .Where(r => r.MovieShow.Id == movieShowId)
            .Select(r => r.Seat.Id)
            .ToListAsync();

        return await dbContext.Seats
            .Where(s => s.CinemaHall.Id == hallId)
            .Select(s => new ASeatStorage(
                s.Id,
                s.SeatNumber,
                s.SeatType,
                !reservedSeatIds.Contains(s.Id)
            ))
            .ToListAsync();
    }

}
