using System;
using Cinematickets.Shared;

namespace Cinematickets.Reservation.Api.Contracts;

public record ReservationQuoteResponseContract
(
    string Id,
    int MovieShowId,
    string MovieTitle,
    string CinemaHallName,
    DateTime StartTime,
    decimal TotalPrice,
    List<SeatPriceDetailRecord> SeatPrices,
    string Note// توضيح يشرح السبب مثلاً: "السعر أعلى لأن اليوم عطلة نهاية الأسبوع"
);

public record SeatPriceDetailRecord(
    int SeatId,
    string SeatNumber,
    SeatType SeatType,
    decimal Price
);

