using System;

namespace Cinematickets.MovieShow.Api.Contracts;

public record MovieShowResponseContract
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
