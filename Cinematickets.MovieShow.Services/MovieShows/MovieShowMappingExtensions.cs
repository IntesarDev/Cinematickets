using System;
using Cinematickets.MovieShow.Api.Contracts;
using Cinematickets.MovieShow.Storage.Contracts;

namespace Cinematickets.MovieShow.Services;

public static class MovieShowMappingExtensions
{
    public static MovieShowResponseContract ToResponseContract(this MovieShowStorageContract storage)
    {
        return new MovieShowResponseContract(
            storage.Id,
            storage.MovieTitle,
            storage.MovieDescription,
            storage.DurationInMinutes,
            storage.PosterUrl,
            storage.CinemaHallName,
            storage.StartTime,
            storage.EndTime
        );
    }
}
