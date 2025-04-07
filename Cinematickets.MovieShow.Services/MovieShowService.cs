using System;
using Cinematickets.MovieShow.Api.Contracts;
using Cinematickets.MovieShow.Storage;

namespace Cinematickets.MovieShow.Services;


public class MovieShowService(IMovieShowRepository repository) : IMovieShowService
{
    public async Task<List<MovieShowResponseContract>> GetAllAsync()
    {
        var storageContracts = await repository.GetAllAsync();
        return storageContracts.Select(ms => ms.ToResponseContract()).ToList();
    }

    public async Task<MovieShowResponseContract?> GetByIdAsync(int id)
    {
        var ms = await repository.GetByIdAsync(id);
        return ms?.ToResponseContract();
    }
}
