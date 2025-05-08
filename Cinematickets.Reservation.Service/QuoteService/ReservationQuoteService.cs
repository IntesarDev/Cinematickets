using Cinematickets.MovieShow.Api.Contracts;
using Cinematickets.Reservation.Api.Contracts;
using Cinematickets.Reservation.Storage;
using Cinematickets.Reservation.Storage.Contracts;
using Cinematickets.Shared;
using Duende.IdentityModel.Client;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Cinematickets.Reservation.Service;

public interface IReservationQuoteService
{
    Task<ReservationQuoteResponseContract> CreateReservationQuoteAsync(ReservationQuoteRequestContract request);
}

public class ReservationQuoteService(IHttpClientFactory httpClientFactory, IReservationQuoteRepository cosmosTemporaryRepo,
    IReservationRepository sqlRepo, IConfiguration configuration) : IReservationQuoteService
{
    public async Task<ReservationQuoteResponseContract> CreateReservationQuoteAsync(ReservationQuoteRequestContract request)
    {
        List<int>? seatIds = request.SeatIds;

        // Check seat availability
        bool availableInSql = await sqlRepo.AreSeatsAvailableAsync(request.MovieShowId, seatIds);
        bool availableInCosmos = !await cosmosTemporaryRepo.AreSeatsTemporarilyReservedAsync(request.MovieShowId, seatIds);
        // لاحظ وجود ! ← لأن الدالة تفحص إذا كانت محجوزة مؤقتًا، وإحنا نريد العكس.

        if (!availableInSql || !availableInCosmos)
            throw new Exception("Some of the selected seats are already reserved or being processed for reservation.");


        // setup http client
        var authority = configuration.GetValue<string>("IdentityHost") ?? throw new Exception("Authority not configured.");
        var client = httpClientFactory.CreateClient();
        var disco = await client.GetDiscoveryDocumentAsync(authority);
        var tokenResponse = await client.RequestClientCredentialsTokenAsync(
            new ClientCredentialsTokenRequest
            {
                Address = disco.TokenEndpoint,
                ClientId = configuration["Identity:ClientId"] ?? throw new Exception("ClientId not configured."),
                ClientSecret = configuration["Identity:ClientSecret"] ?? throw new Exception("ClientSecret not configured."),
                Scope = configuration["Identity:Scope"] ?? throw new Exception("Scope not configured.")
            }
        );
        client.SetBearerToken(tokenResponse.AccessToken!);
        //==================
        // حتى نخلي الانوم ينقرى كسترنج مو كأرقام
        JsonSerializerOptions? jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
        jsonOptions.Converters.Add(new JsonStringEnumConverter());
        //===================
        // Fetch seat information
        string? urlSeats = $"{configuration.GetValue<string>("MovieShowApiHost")}/api/seats/{request.MovieShowId}";
        SeatsListResponseContract? seatsResponse = await client.GetFromJsonAsync<SeatsListResponseContract>(urlSeats, jsonOptions);
        if (seatsResponse == null)
            throw new Exception("Failed to fetch seat information from the MovieShow API.");
        //===================
        // Fetch movie show information
        var urlShow = $"{configuration.GetValue<string>("MovieShowApiHost")}/api/movieshows/{request.MovieShowId}";
        MovieShowResponseContract? movieShowDetails = await client.GetFromJsonAsync<MovieShowResponseContract>(urlShow, jsonOptions);
        if (movieShowDetails == null)
            throw new Exception("Failed to fetch movie show details from the MovieShow API.");
        //===================
        // Select seats
        List<ASeat>? selectedSeats = seatsResponse.Seats.Where(seat => request.SeatIds.Contains(seat.SeatId)).ToList();
        if (selectedSeats.Count != request.SeatIds.Count)
            throw new Exception("Some of the selected seats do not belong to the associated cinema hall for this show.");
        //===================
        // Calculate prices
        bool isWeekend = movieShowDetails.StartTime.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;
        List<SeatPriceDetail>? seatPrices = selectedSeats.Select(seat =>
        {
            decimal price = seat.SeatType == SeatType.VIP
                ? (isWeekend ? 15.0m : 12.0m)
                : (isWeekend ? 10.0m : 8.0m);

            return new SeatPriceDetail(seat.SeatId, seat.SeatNumber, seat.SeatType, price);
        }).ToList();

        decimal total = seatPrices.Sum(p => p.Price);

        // Store temporary reservation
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

        await cosmosTemporaryRepo.CreateAsync(quote);

        string note = isWeekend ? "Weekend" : "Weekday";
        return quote.ToResponseContract(note);
    }
}
