using System;
using Cinematickets.Shared;

namespace Cinematickets.MovieShow.Api.Contracts;

public record SeatsListResponseContract(
    int MovieShowId,
    List<SeatOfHall> Seats
);
public record SeatOfHall(
    int SeatId,
    string SeatNumber,
    SeatType SeatType,
    bool IsAvailable
);
