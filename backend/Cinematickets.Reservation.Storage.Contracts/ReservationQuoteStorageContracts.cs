using System;
using Cinematickets.Shared;

namespace Cinematickets.Reservation.Storage.Contracts;

public record ReservationQuoteStorageContracts
(
    string id,
    int MovieShowId,
    string MovieTitle,
    string CinemaHallName,
    DateTime StartTime,
    List<int> SeatIds,
    decimal TotalPrice,
    List<SeatPriceDetail> SeatPrices,
    string? TicketUrl,
    DateTime CreatedAt

);

public record SeatPriceDetail(
    int SeatId,
    string SeatNumber,
    SeatType SeatType,
    decimal Price
);


