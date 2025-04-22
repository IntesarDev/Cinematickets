using Cinematickets.MovieShow.Services.Movies;
using Cinematickets.MovieShow.Storage.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Cinematickets.MovieShow.Api.Controllers
{
    [ApiController]
    [Route("api/movies")]
    public class MoviesController(IMovieService service) : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult<MovieStorageContract>> CreateMovie([FromForm] MovieCreateRequest request)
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
        public async Task<ActionResult<MovieStorageContract>> GetMovieById(int id)
        {
            try
            {
                var result = await service.GetMovieByIdAsync(id);
                if (result is null)
                    return NotFound(new { message = "الفيلم غير موجود." });

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<ActionResult<List<MovieStorageContract>>> GetAllMovies()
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
        public async Task<ActionResult<MovieStorageContract>> UpdateMovie(int id, [FromForm] MovieCreateRequest request)
        {
            try
            {
                var result = await service.UpdateMovieAsync(id, request);
                return Ok(result);
            }
            catch (KeyNotFoundException)
            {
                return NotFound(new { message = "الفيلم غير موجود." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMovie(int id)
        {
            try
            {
                // ✅ نحذف الفيلم من SQL وأيضًا صورة البوستر من Azure Blob
                var deleted = await service.DeleteMovieAsync(id);
                if (!deleted)
                    return NotFound(new { message = "الفيلم غير موجود." });

                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

    }
}
