using System;
using Cinematickets.Shared;

namespace Cinematickets.MovieShow.Storage.Contracts;

public record SeatsListStorageContract
(
    int MovieShowId,
    List<SeatOfHallStorage> Seats
);
public record SeatOfHallStorage
(
    int SeatId,
    string SeatNumber,
    SeatType SeatType,
    bool IsAvailable
);
