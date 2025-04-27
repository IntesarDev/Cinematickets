using System;

namespace Cinematickets.MovieShow.Api.Contracts.Movie;

public record MovieResponseContract
(
    int Id,
    string Title,
    string? Description,
    int DurationInMinutes,
    string PosterUrl

);
