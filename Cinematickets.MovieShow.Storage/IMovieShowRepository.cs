using System;
using Cinematickets.MovieShow.Storage.Contracts;

namespace Cinematickets.MovieShow.Storage;

public interface IMovieShowRepository
{
    Task<List<MovieShowStorageContract>> GetAllAsync();
    Task<MovieShowStorageContract?> GetByIdAsync(int id);

}
