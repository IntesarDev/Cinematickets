using Cinematickets.MovieShow.Api.Contracts;
using Cinematickets.Reservation.Api.Contracts;
using Cinematickets.Reservation.Storage;
using Cinematickets.Reservation.Storage.Contracts;
using Cinematickets.Shared;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Cinematickets.Reservation.Service;

public interface IReservationQuoteService
{
    Task<ReservationQuoteResponseContract> CreateReservationQuoteAsync(ReservationQuoteRequestContract request);
}

public class ReservationQuoteService(
    IHttpClientFactory httpClientFactory,
    IReservationQuoteRepository repository,
    IReservationRepository reservationRepo,
    IConfiguration configuration
) : IReservationQuoteService
{
    public async Task<ReservationQuoteResponseContract> CreateReservationQuoteAsync(ReservationQuoteRequestContract request)
    {
        var seatIds = request.SeatIds;

        // ✅ Check seat availability
        var availableInSql = await reservationRepo.AreSeatsAvailableAsync(request.MovieShowId, seatIds);
        var availableInCosmos = !await repository.AreSeatsTemporarilyReservedAsync(request.MovieShowId, seatIds);

        if (!availableInSql || !availableInCosmos)
            throw new Exception("Some of the selected seats are already reserved or being processed for reservation.");

        var client = httpClientFactory.CreateClient();

        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
        jsonOptions.Converters.Add(new JsonStringEnumConverter());

        // ✅ Fetch seat information
        var urlSeats = $"{configuration.GetValue<string>("MovieShowApiHost")}/api/seats/{request.MovieShowId}";
        SeatsListResponseContract? seatsResponse = await client.GetFromJsonAsync<SeatsListResponseContract>(urlSeats, jsonOptions);
        if (seatsResponse == null)
            throw new Exception("Failed to fetch seat information from the MovieShow API.");

        // ✅ Fetch movie show information
        var urlShow = $"{configuration.GetValue<string>("MovieShowApiHost")}/api/movieshows/{request.MovieShowId}";
        MovieShowResponseContract? movieShowDetails = await client.GetFromJsonAsync<MovieShowResponseContract>(urlShow, jsonOptions);
        if (movieShowDetails == null)
            throw new Exception("Failed to fetch movie show details from the MovieShow API.");

        // ✅ Select seats
        var selectedSeats = seatsResponse.Seats
            .Where(seat => request.SeatIds.Contains(seat.SeatId))
            .ToList();

        if (selectedSeats.Count != request.SeatIds.Count)
            throw new Exception("Some of the selected seats do not belong to the associated cinema hall for this show.");

        // ✅ Calculate prices
        bool isWeekend = movieShowDetails.StartTime.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;
        var seatPrices = selectedSeats.Select(seat =>
        {
            decimal price = seat.SeatType == SeatType.VIP
                ? (isWeekend ? 15.0m : 12.0m)
                : (isWeekend ? 10.0m : 8.0m);

            return new SeatPriceDetail(seat.SeatId, seat.SeatNumber, seat.SeatType, price);
        }).ToList();

        decimal total = seatPrices.Sum(p => p.Price);

        // ✅ Store temporary reservation
        var quote = new ReservationQuoteStorageContracts(
            id: Guid.NewGuid().ToString(),
            MovieShowId: request.MovieShowId,
            MovieTitle: movieShowDetails.MovieTitle,
            CinemaHallName: movieShowDetails.CinemaHallName,
            StartTime: movieShowDetails.StartTime,
            SeatIds: request.SeatIds,
            TotalPrice: total,
            SeatPrices: seatPrices,
            TicketUrl: null,
            CreatedAt: DateTime.UtcNow
        );

        await repository.CreateAsync(quote);

        string note = isWeekend ? "Weekend" : "Weekday";
        return quote.ToResponseContract(note);
    }
}
