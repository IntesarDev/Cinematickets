namespace Cinematickets.MovieShow.Api.Contracts;

public record MovieShowCreateRequest(
    int MovieId,
    int CinemaHallId,
    DateTime StartTime,
    DateTime EndTime
);
