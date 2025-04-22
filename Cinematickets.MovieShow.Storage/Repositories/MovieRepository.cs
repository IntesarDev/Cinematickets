using System;
using Cinematickets.MovieShow.Domain;
using Cinematickets.MovieShow.Storage;
using Microsoft.EntityFrameworkCore;
namespace Cinematickets.Shared.SqlStorage.Repositories;
public interface IMovieRepository
{
    Task AddMovieAsync(Movie movie);
    Task<Movie?> GetByIdAsync(int id);
    Task<List<Movie>> GetAllAsync();
    Task UpdateMovieAsync(Movie movie);
    Task DeleteMovieAsync(Movie movie);
    Task<bool> ExistsByTitleAsync(string title);
}
public class MovieRepository(MovieShowDbContext context) : IMovieRepository
{
 
    public async Task AddMovieAsync(Movie movie)
    {
        context.Movies.Add(movie);
        await context.SaveChangesAsync();
    }

    public async Task<Movie?> GetByIdAsync(int id)
    {
        return await context.Movies.FindAsync(id);
    }

    public async Task<List<Movie>> GetAllAsync()
    {
        return await context.Movies.ToListAsync();
    }

    public async Task UpdateMovieAsync(Movie movie)
    {
        context.Movies.Update(movie);
        await context.SaveChangesAsync();
    }

    public async Task DeleteMovieAsync(Movie movie)
    {
        context.Movies.Remove(movie);
        await context.SaveChangesAsync();
    }

    public async Task<bool> ExistsByTitleAsync(string title)
    {
        return await context.Movies.AnyAsync(m => m.Title.ToLower() == title.ToLower());
    }
}
