using Cinematickets.MovieShow.Domain;
using Cinematickets.MovieShow.Storage.Contracts;

namespace Cinematickets.MovieShow.Services.Movies;

public static class MovieServiceMappingExtensions
{
    public static Movie ToEntity(this MovieStorageContract contract)
        => new()
        {
            Id = contract.Id,
            Title = contract.Title,
            Description = contract.Description,
            DurationInMinutes = contract.DurationInMinutes,
            PosterUrl = contract.PosterUrl
        };

    public static MovieStorageContract ToStorageContract(this Movie movie)
        => new(
            Id: movie.Id,
            Title: movie.Title,
            Description: movie.Description,
            DurationInMinutes: movie.DurationInMinutes,
            PosterUrl: movie.PosterUrl
        );

}
