using Cinematickets.MovieShow.Storage.Contracts;
using Cinematickets.Shared.SqlStorage.Repositories;
using Cinematickets.Shared.BlobStorage;
using Cinematickets.MovieShow.Api.Contracts.Movie;
using Cinematickets.MovieShow.Domain;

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

            if (request.PosterFile is not { Length: > 0 })
                throw new Exception("Please select a valid poster image.");

            if (await repository.ExistsByTitleAsync(request.Title))
                throw new Exception("A movie with this title already exists.");
            //كلمة بوستر + _ + معرف فريد + الاكستنشن فقط من ملف الصورة مثل جاي بي جي
            string posterName = $"{request.Title.Replace(" ", "")}_{Guid.NewGuid()}{Path.GetExtension(request.PosterFile.FileName)}";
            // اخذنا الاسم اللي ولدناه فوق + اخذنا البوستر اللي اجانه من الركوست و وديناه لدالة ابلود في البلوب ريبوستري
            string posterUrl = await blobRepo.UploadPosterAsync(posterName, request.PosterFile);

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
        var existing = await repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("The movie does not exist.");

        try
        {
            if (request.PosterFile is { Length: > 0 })
            {
                if (!string.IsNullOrWhiteSpace(existing.PosterUrl))
                    await blobRepo.DeletePosterByUrlAsync(existing.PosterUrl);
                string? blobName = $"{request.Title.Replace(" ", "")}_{Guid.NewGuid()}{Path.GetExtension(request.PosterFile.FileName)}";
                existing.PosterUrl = await blobRepo.UploadPosterAsync(blobName, request.PosterFile);
            }

            existing.Title = request.Title;
            existing.Description = request.Description;
            existing.DurationInMinutes = request.DurationInMinutes;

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
