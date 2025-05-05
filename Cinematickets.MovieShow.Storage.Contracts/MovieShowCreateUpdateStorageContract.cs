namespace Cinematickets.MovieShow.Storage.Contracts;

public record MovieShowCreateUpdateStorageContract(
    int MovieId,
    int CinemaHallId,
    DateTime StartTime,
    DateTime EndTime
);
