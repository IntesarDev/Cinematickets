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
    }
}
