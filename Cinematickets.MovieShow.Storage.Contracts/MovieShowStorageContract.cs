using System;

namespace Cinematickets.MovieShow.Storage.Contracts;
public record MovieShowStorageContract
(
    int Id,
    string MovieTitle,
    string? MovieDescription,
    int DurationInMinutes,
    string PosterUrl,
    string CinemaHallName,
    DateTime StartTime,
    DateTime EndTime    
);
