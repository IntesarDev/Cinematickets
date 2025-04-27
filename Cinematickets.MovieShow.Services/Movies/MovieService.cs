using Cinematickets.MovieShow.Storage.Contracts;
using Cinematickets.Shared.SqlStorage.Repositories;
using Cinematickets.Shared.BlobStorage;
using Cinematickets.MovieShow.Api.Contracts.Movie;

namespace Cinematickets.MovieShow.Services.Movies;

public interface IMovieService
{
    Task<MovieResponseContract> CreateMovieAsync(MovieCreateRequest request);
    Task<MovieResponseContract?> GetMovieByIdAsync(int id);
    Task<List<MovieResponseContract>> GetAllMoviesAsync();
    Task<MovieResponseContract> UpdateMovieAsync(int id, MovieCreateRequest request);
    Task<bool> DeleteMovieAsync(int id);
}

public class MovieService(IMovieRepository repository, IMoviePosterBlobRepository blobRepo) : IMovieService
{
    public async Task<MovieResponseContract> CreateMovieAsync(MovieCreateRequest request)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Title))
                throw new Exception("Movie title cannot be empty.");

            if (request.PosterFile is null || request.PosterFile.Length == 0)
                throw new Exception("Please select a valid poster image.");

            var exists = await repository.ExistsByTitleAsync(request.Title);
            if (exists)
                throw new Exception("A movie with this title already exists.");

            string posterUrl;
            try
            {
                var blobName = $"poster_{Guid.NewGuid()}{Path.GetExtension(request.PosterFile.FileName)}";
                posterUrl = await blobRepo.UploadPosterAsync(blobName, request.PosterFile);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to upload poster to Blob Storage: {ex.Message}");
            }

            var contract = new MovieStorageContract(
                Id: 0,
                Title: request.Title,
                Description: request.Description,
                DurationInMinutes: request.DurationInMinutes,
                PosterUrl: posterUrl
            );

            var entity = contract.ToEntity();
            await repository.AddMovieAsync(entity);
            return entity.ToStorageContract().ToResponse();
        }
        catch (Exception ex)
        {
            throw new Exception($"Error while creating the movie: {ex.Message}");
        }
    }

    public async Task<MovieResponseContract?> GetMovieByIdAsync(int id)
    {
        var movie = await repository.GetByIdAsync(id);
        return movie?.ToStorageContract().ToResponse();
    }

    public async Task<List<MovieResponseContract>> GetAllMoviesAsync()
    {
        var movies = await repository.GetAllAsync();
        return movies.Select(m => m.ToStorageContract().ToResponse()).ToList();
    }

    public async Task<MovieResponseContract> UpdateMovieAsync(int id, MovieCreateRequest request)
    {
        var existing = await repository.GetByIdAsync(id);
        if (existing == null)
            throw new KeyNotFoundException("The movie does not exist.");

        string posterUrl = existing.PosterUrl;

        try
        {
            if (request.PosterFile is not null && request.PosterFile.Length > 0)
            {
                if (!string.IsNullOrWhiteSpace(existing.PosterUrl))
                {
                    try
                    {
                        await blobRepo.DeletePosterByUrlAsync(existing.PosterUrl);
                    }
                    catch (Exception ex)
                    {
                        throw new Exception($"Failed to delete the old poster: {ex.Message}");
                    }
                }

                var blobName = $"poster_{Guid.NewGuid()}{Path.GetExtension(request.PosterFile.FileName)}";
                posterUrl = await blobRepo.UploadPosterAsync(blobName, request.PosterFile);
            }

            existing.Title = request.Title;
            existing.Description = request.Description;
            existing.DurationInMinutes = request.DurationInMinutes;
            existing.PosterUrl = posterUrl;

            await repository.UpdateMovieAsync(existing);
            return existing.ToStorageContract().ToResponse();
        }
        catch (Exception ex)
        {
            throw new Exception($"Error while updating the movie: {ex.Message}");
        }
    }

    public async Task<bool> DeleteMovieAsync(int id)
    {
        try
        {
            var existing = await repository.GetByIdAsync(id);
            if (existing == null)
                return false;

            if (!string.IsNullOrWhiteSpace(existing.PosterUrl))
            {
                await blobRepo.DeletePosterByUrlAsync(existing.PosterUrl);
            }

            await repository.DeleteMovieAsync(existing);
            return true;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error while deleting the movie: {ex.Message}");
        }
    }
}
