using System;
using Cinematickets.MovieShow.Api.Contracts;

namespace Cinematickets.MovieShow.Services;
public interface IMovieShowService
{
    Task<List<MovieShowResponseContract>> GetAllAsync();
    Task<MovieShowResponseContract?> GetByIdAsync(int id);
}
