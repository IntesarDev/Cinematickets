using Cinematickets.MovieShow.Api.Contracts;
using Cinematickets.MovieShow.Services.Seats;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Cinematickets.MovieShow.Api.Controllers
{
   
    [ApiController]
    [Authorize]
    [Route("api/seats")]
    public class SeatsController(ISeatsServices service) : ControllerBase
    {
        [HttpGet("{movieShowId}")]
        [Authorize(Policy = "ReadPolicy")]
        public async Task<ActionResult<SeatsListResponseContract>> GetSeats(int movieShowId)
        {
            try
            {
                var response = await service.GetSeatsOfShowAsync(movieShowId);
                return Ok(response);
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("No movie show found"))
                    return NotFound(new { message = ex.Message });

                return StatusCode(500, new { message = "An error occurred while processing the request.", details = ex.Message });
            }
        }
    }

}
