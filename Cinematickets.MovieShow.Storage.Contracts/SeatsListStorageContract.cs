using Cinematickets.Shared;

namespace Cinematickets.MovieShow.Storage.Contracts;

public record SeatsListStorageContract
(
    int MovieShowId,
    List<ASeatStorage> Seats
);
public record ASeatStorage
(
    int SeatId,
    string SeatNumber,
    SeatType SeatType,
    bool IsAvailable
);
