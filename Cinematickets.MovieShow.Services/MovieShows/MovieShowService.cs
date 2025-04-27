using Cinematickets.MovieShow.Api.Contracts;
using Cinematickets.MovieShow.Storage;

namespace Cinematickets.MovieShow.Services;

public interface IMovieShowService
{
    Task<List<MovieShowResponseContract>> GetAllAsync();
    Task<MovieShowResponseContract?> GetByIdAsync(int id);
    Task<List<MovieShowResponseContract>> GetByMovieIdAsync(int movieId);
    Task<MovieShowResponseContract> CreateAsync(MovieShowCreateRequest request);
    Task UpdateAsync(int id, MovieShowCreateRequest request);
    Task DeleteAsync(int id);
}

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
    public async Task<List<MovieShowResponseContract>> GetByMovieIdAsync(int movieId)
    {
        var movieShows = await repository.GetByMovieIdAsync(movieId);

        return movieShows.Select(ms => ms.ToResponseContract()).ToList();
    }


    public async Task<MovieShowResponseContract> CreateAsync(MovieShowCreateRequest request)
    {
        if (!await repository.CheckMovieExistsAsync(request.MovieId))
            throw new Exception("The selected movie does not exist.");

        if (!await repository.CheckCinemaHallExistsAsync(request.CinemaHallId))
            throw new Exception("The selected cinema hall does not exist.");

        if (request.StartTime >= request.EndTime)
            throw new Exception("Start time must be before end time.");

        var contract = request.ToStorageContract();
        var newId = await repository.CreateAsync(contract);

        var created = await repository.GetByIdAsync(newId);
        if (created is null)
            throw new Exception("Failed to retrieve the created movie show.");

        return created.ToResponseContract();
    }

    public async Task UpdateAsync(int id, MovieShowCreateRequest request)
    {
        var existing = await repository.GetByIdAsync(id);
        if (existing is null)
            throw new Exception("The movie show does not exist and cannot be updated.");

        if (!await repository.CheckMovieExistsAsync(request.MovieId))
            throw new Exception("The selected movie does not exist.");

        if (!await repository.CheckCinemaHallExistsAsync(request.CinemaHallId))
            throw new Exception("The selected cinema hall does not exist.");

        if (request.StartTime >= request.EndTime)
            throw new Exception("Start time must be before end time.");

        var storageContract = request.ToStorageContract(id);
        await repository.UpdateAsync(id, storageContract);
    }

    public async Task DeleteAsync(int id)
    {
        await repository.DeleteAsync(id);
    }
}
