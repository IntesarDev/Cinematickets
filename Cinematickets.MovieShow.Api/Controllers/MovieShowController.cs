using Cinematickets.MovieShow.Api.Contracts;
using Cinematickets.MovieShow.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Cinematickets.MovieShow.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/movieshows")]
    public class MovieShowController(IMovieShowService service) : ControllerBase
    {
        //===============================================================================================
        [HttpGet]
        [Authorize(Policy = "ReadPolicy")]
        public async Task<ActionResult<List<MovieShowResponseContract>>> GetAll()
        {
            var result = await service.GetAllAsync();
            return Ok(result);
        }
        //===============================================================================================
        [HttpGet("{id}")]
        [Authorize(Policy = "ReadPolicy")]
        public async Task<ActionResult<MovieShowResponseContract>> GetById(int id)
        {
            var result = await service.GetByIdAsync(id);
            if (result is null)
                return NotFound();

            return Ok(result);
        }
        //===============================================================================================
        [HttpGet("by-movie/{movieId}")]
        [Authorize(Policy = "ReadPolicy")]
        public async Task<ActionResult<List<MovieShowResponseContract>>> GetByMovieId(int movieId)
        {
            var result = await service.GetAllByMovieIdAsync(movieId);

            if (result == null || result.Count == 0)
                return NotFound($"No movie shows found for movie with ID {movieId}.");

            return Ok(result);
        }
        //===============================================================================================
        [HttpPost]
        [EnableRateLimiting("movieshows-limiter")]
        [Authorize(Policy = "WritePolicy")]
        public async Task<ActionResult<MovieShowResponseContract>> Create([FromBody] MovieShowCreateRequest request)
        {
            try
            {
                var result = await service.CreateAsync(request);

                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException?.Message ?? ex.Message);
            }
        }
        //===============================================================================================
        [HttpPut("{id}")]
        [EnableRateLimiting("movieshows-limiter")]
        [Authorize(Policy = "WritePolicy")]
        public async Task<ActionResult> Update(int id, [FromBody] MovieShowCreateRequest request)
        {
            try
            {
                await service.UpdateAsync(id, request);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.InnerException?.Message ?? ex.Message);
            }
        }
        //===============================================================================================
        [HttpDelete("{id}")]
        [Authorize(Policy = "WritePolicy")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                await service.DeleteAsync(id);
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
