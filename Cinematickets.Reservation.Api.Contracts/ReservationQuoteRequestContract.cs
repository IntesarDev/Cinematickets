using System;

namespace Cinematickets.Reservation.Api.Contracts;

public record ReservationQuoteRequestContract
(
    int MovieShowId,
    List<int> SeatIds
);

