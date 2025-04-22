namespace Cinematickets.MovieShow.Storage.Contracts;

public record MovieShowStorageContract(
    int Id,
    int MovieId,
    string MovieTitle,
    string? MovieDescription,
    int DurationInMinutes,
    string PosterUrl,
    int CinemaHallId,
    string CinemaHallName,
    DateTime StartTime,
    DateTime EndTime
);
