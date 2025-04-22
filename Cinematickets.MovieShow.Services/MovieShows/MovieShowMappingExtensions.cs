using System;
using Cinematickets.MovieShow.Api.Contracts;
using Cinematickets.MovieShow.Storage.Contracts;

namespace Cinematickets.MovieShow.Services;

public static class MovieShowMappingExtensions
{
    // 🔵 من MovieShowCreateRequest إلى MovieShowStorageContract (بدون Id)
    public static MovieShowStorageContract ToStorageContract(this MovieShowCreateRequest request, int id = 0)
    => new(
        Id: id,
        MovieId: request.MovieId,
        MovieTitle: "", // ما نعرفه من الـ Request
        MovieDescription: "",
        DurationInMinutes: 0,
        PosterUrl: "",
        CinemaHallId: request.CinemaHallId,
        CinemaHallName: "",
        StartTime: request.StartTime,
        EndTime: request.EndTime
    );


    // 🟢 من MovieShowStorageContract إلى MovieShowResponseContract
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
