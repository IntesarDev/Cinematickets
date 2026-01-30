namespace Cinematickets.Reservation.Service;

using Cinematickets.Reservation.Api.Contracts;
using Cinematickets.Reservation.Storage.Contracts;

public static class ReservationQuoteMappingExtensions
{
    // لازم نغير هاي الدالة بحيث متاخذ ملاحظة هم ، ونضيف الملاحظة بالسيرفس
    public static ReservationQuoteResponseContract ToResponseContract(this ReservationQuoteStorageContracts quote, string note)
    {
        return new ReservationQuoteResponseContract
        (
            quote.id,
            quote.MovieShowId,
            quote.MovieTitle,
            quote.CinemaHallName,
            quote.StartTime,
            quote.TotalPrice,
            quote.SeatPrices.Select(s =>
                new SeatPriceDetailRecord(s.SeatId, s.SeatNumber, s.SeatType, s.Price)).ToList(),
            note
        );
    }

}
