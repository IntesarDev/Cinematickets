using Cinematickets.MovieShow.Api.Contracts;
using Cinematickets.MovieShow.Domain;
using Cinematickets.MovieShow.Storage;
using Cinematickets.MovieShow.Storage.Contracts;

namespace Cinematickets.MovieShow.Services;

public interface IMovieShowService
{
    Task<List<MovieShowResponseContract>> GetAllAsync();
    Task<MovieShowResponseContract?> GetByIdAsync(int id);
    Task<List<MovieShowResponseContract>> GetAllByMovieIdAsync(int movieId);
    Task<MovieShowResponseContract> CreateAsync(MovieShowCreateRequest request);
    Task UpdateAsync(int id, MovieShowCreateRequest request);
    Task DeleteAsync(int id);
}

public class MovieShowService(IMovieShowRepository repository) : IMovieShowService
{
    public async Task<MovieShowResponseContract> CreateAsync(MovieShowCreateRequest request)
    {
        if (!await repository.CheckCinemaHallExistsAsync(request.CinemaHallId))
            throw new Exception("The selected cinema hall does not exist.");

        Movie? movie = await repository.GetMovieByIdAsync(request.MovieId)
            ?? throw new Exception("The selected movie does not exist.");

        if (request.StartTime < DateTime.UtcNow)
            throw new Exception("Cannot create a movie show in the past.");

        MovieShowCreateUpdateStorageContract? contract = request.ToCreateUpdateStorageContract(movie.DurationInMinutes);

        if (await repository.IsOverlappingAsync(contract.CinemaHallId, contract.StartTime, contract.EndTime))
            throw new Exception("There is already a movie show scheduled in this time range in the selected cinema hall.");

        int newId = await repository.CreateAsync(contract);
        MovieShowStorageContract? created = await repository.GetByIdAsync(newId)
            ?? throw new Exception("Failed to retrieve the created movie show.");

        return created.ToResponseContract();
    }

    public async Task<List<MovieShowResponseContract>> GetAllAsync()
    {
        List<MovieShowStorageContract> storageContracts = await repository.GetAllAsync();
        return storageContracts.Select(ms => ms.ToResponseContract()).ToList();
    }

    public async Task<MovieShowResponseContract?> GetByIdAsync(int id)
    {
        MovieShowStorageContract? contract = await repository.GetByIdAsync(id);
        return contract?.ToResponseContract();
    }
    public async Task<List<MovieShowResponseContract>> GetAllByMovieIdAsync(int movieId)
    {
        List<MovieShowStorageContract>? movieShows = await repository.GetAllByMovieIdAsync(movieId);
        return movieShows.Select(ms => ms.ToResponseContract()).ToList();
    }
    public async Task UpdateAsync(int id, MovieShowCreateRequest request)
    {
        MovieShowStorageContract? existingMovieShow = await repository.GetByIdAsync(id)
            ?? throw new Exception("The movie show does not exist so cannot be updated.");

        if (!await repository.CheckCinemaHallExistsAsync(request.CinemaHallId))
            throw new Exception("The selected cinema hall does not exist.");

        Movie? movie = await repository.GetMovieByIdAsync(request.MovieId)
            ?? throw new Exception("The selected movie does not exist.");

        if (request.StartTime < DateTime.UtcNow)
            throw new Exception("Cannot update a movie show to start in the past.");

        MovieShowCreateUpdateStorageContract? contract = request.ToCreateUpdateStorageContract(movie.DurationInMinutes);

        if (await repository.IsOverlappingAsync(contract.CinemaHallId, contract.StartTime, contract.EndTime, id))
            throw new Exception("There is already another movie show scheduled in this time range in the selected cinema hall.");

        await repository.UpdateAsync(id, contract);
    }

    public async Task DeleteAsync(int id)
    {
        await repository.DeleteAsync(id);
    }
}
