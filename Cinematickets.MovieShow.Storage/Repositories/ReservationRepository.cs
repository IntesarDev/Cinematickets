using Cinematickets.MovieShow.Domain;
using Cinematickets.MovieShow.Storage;
using Microsoft.EntityFrameworkCore;

namespace Cinematickets.Reservation.Storage;

public interface IReservationRepository
{
    Task MarkSeatsAsReservedAsync(string quoteId, int movieShowId, List<int> seatIds);
    Task<bool> AreSeatsAvailableAsync(int movieShowId, List<int> seatIds);
}

public class ReservationRepository(MovieShowDbContext context) : IReservationRepository
{

    //من ننطيه عرض ولسته من الايديات وسعر يسويه محجز يضيفه بتابيل الكراسي المحجوزه
    public async Task MarkSeatsAsReservedAsync(string quoteId, int movieShowId, List<int> seatIds)
    {
        foreach (var seatId in seatIds)
        {
            var reserved = new ReservedSeatsMovieShow
            {
                ReservationQuoteId = quoteId,
                MovieShowId = movieShowId,
                SeatId = seatId
            };

            context.ReservedSeatsMovieShows.Add(reserved);
        }

        await context.SaveChangesAsync();
    }
    

    //دالة نتحقق بجدول الكراسي المحجوزة موجودة هذه الكراسي الي حنطيهياهبالنسبة لعرض محدد
    public async Task<bool> AreSeatsAvailableAsync(int movieShowId, List<int> seatIds)
    {
        return !await context.ReservedSeatsMovieShows
            .AnyAsync(r => r.MovieShowId == movieShowId && seatIds.Contains(r.SeatId));
    }
}
