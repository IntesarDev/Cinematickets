using Cinematickets.MovieShow.Api.Contracts;
using Cinematickets.MovieShow.Storage.Contracts;

namespace Cinematickets.MovieShow.Services;

public static class MovieShowMappingExtensions
{
    public static MovieShowCreateUpdateStorageContract ToCreateUpdateStorageContract(this MovieShowCreateRequest request, int duration)
        => new(
            MovieId: request.MovieId,
            CinemaHallId: request.CinemaHallId,
            StartTime: request.StartTime,
            EndTime: request.StartTime.AddMinutes(duration)
        );
    public static MovieShowResponseContract ToResponseContract(this MovieShowStorageContract storage)
        => new(
            Id: storage.Id, // هذا يبقى من البيانات اللي جايه من الريبو
            MovieTitle: storage.MovieTitle,
            MovieDescription: storage.MovieDescription,
            DurationInMinutes: storage.DurationInMinutes,
            PosterUrl: storage.PosterUrl,
            CinemaHallName: storage.CinemaHallName,
            StartTime: storage.StartTime,
            EndTime: storage.EndTime
        );
}
