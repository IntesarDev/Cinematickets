using Cinematickets.MovieShow.Api.Contracts.Movie;
using Cinematickets.MovieShow.Services.Movies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Cinematickets.MovieShow.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/movies")]
    public class MoviesController(IMovieService service) : ControllerBase
    {
        [HttpPost]
        [EnableRateLimiting("movieshows-limiter")]
        [Authorize(Policy = "WritePolicy")]
        public async Task<ActionResult<MovieResponseContract>> CreateMovie([FromForm] MovieCreateRequest request)
        {
            try
            {
                var result = await service.CreateMovieAsync(request);
                return CreatedAtAction(nameof(GetMovieById), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{id}")]
        [Authorize(Policy = "ReadPolicy")]
        public async Task<ActionResult<MovieResponseContract>> GetMovieById(int id)
        {
            try
            {
                var result = await service.GetMovieByIdAsync(id);
                if (result is null)
                    return NotFound(new { message = "Movie not found." });

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet]
        [Authorize(Policy = "ReadPolicy")]
        public async Task<ActionResult<List<MovieResponseContract>>> GetAllMovies()
        {
            try
            {
                var result = await service.GetAllMoviesAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        [EnableRateLimiting("movieshows-limiter")]
        [Authorize(Policy = "WritePolicy")]
        public async Task<ActionResult<MovieResponseContract>> UpdateMovie(int id, [FromForm] MovieCreateRequest request)
        {
            try
            {
                var result = await service.UpdateMovieAsync(id, request);
                return Ok(result);
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { message = "Movie not found." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "WritePolicy")]
        public async Task<IActionResult> DeleteMovie(int id)
        {
            try
            {
                var deleted = await service.DeleteMovieAsync(id);
                if (!deleted)
                    return NotFound(new { message = "Movie not found." });

                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
