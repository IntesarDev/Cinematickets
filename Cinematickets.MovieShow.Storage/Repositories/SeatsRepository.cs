using Cinematickets.MovieShow.Storage.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Cinematickets.MovieShow.Storage.Repositories;

public interface ISeatsRepository
{
    Task<List<SeatOfHallStorage>> GetSeatsWithAvailabilityAsync(int movieShowId);
}
public class SeatsRepository(MovieShowDbContext dbContext) : ISeatsRepository
{
    public async Task<List<SeatOfHallStorage>> GetSeatsWithAvailabilityAsync(int movieShowId)
    {
        // نجيب ايدي القاعة من العرض
        int hallId = await dbContext.MovieShows
            .Where(ms => ms.Id == movieShowId)
            .Select(ms => ms.CinemaHall.Id)
            .FirstOrDefaultAsync();

        if (hallId == 0)
            return new(); // العرض مو موجود

        // نجيب لسته من ايديات الكراسي المحجوزة
        List<int> reservedSeatIds = await dbContext.ReservedSeatsMovieShows
            .Where(r => r.MovieShow.Id == movieShowId)
            .Select(r => r.Seat.Id)
            .ToListAsync();

        // نجيب الكراسي ونتأكد إذا متاحة أو لا
        return await dbContext.Seats
            .Where(s => s.CinemaHall.Id == hallId)
            .Select(s => new SeatOfHallStorage(
                s.Id,
                s.SeatNumber,
                s.SeatType,
                !reservedSeatIds.Contains(s.Id)
            ))
            .ToListAsync();
    }
}
