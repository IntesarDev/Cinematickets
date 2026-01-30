using Cinematickets.Shared;

namespace Cinematickets.MovieShow.Api.Contracts;

public record SeatsListResponseContract(
    int MovieShowId,
    List<ASeat> Seats
);
public record ASeat(
    int SeatId,
    string SeatNumber,
    SeatType SeatType,
    bool IsAvailable
);
