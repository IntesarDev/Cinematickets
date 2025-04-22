using Cinematickets.MovieShow.Api.Contracts;
using Cinematickets.MovieShow.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Cinematickets.MovieShow.Api.Controllers
{
    [ApiController]
    [Route("api/movieshows")]
    public class MovieShowController(IMovieShowService service) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<MovieShowResponseContract>>> GetAll()
        {
            var result = await service.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MovieShowResponseContract>> GetById(int id)
        {
            var result = await service.GetByIdAsync(id);
            if (result is null)
                return NotFound();

            return Ok(result);
        }
        // ✅ POST: /api/movieshows
        [HttpPost]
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

        // ✅ PUT: /api/movieshows/{id}
        [HttpPut("{id}")]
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


        // ✅ DELETE: /api/movieshows/{id}
        [HttpDelete("{id}")]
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
