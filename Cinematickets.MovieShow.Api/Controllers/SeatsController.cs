using Cinematickets.MovieShow.Api.Contracts;
using Cinematickets.MovieShow.Services.Seats;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Cinematickets.MovieShow.Api.Controllers
{
    [Route("api/seats")]
    [ApiController]
    public class SeatsController(ISeatsServices service) : ControllerBase
    {
        [HttpGet("{movieShowId}")]
        public async Task<ActionResult<SeatsListResponseContract>> GetSeats(int movieShowId)
        {
            var storageResult = await service.GetSeatsOfShowAsync(movieShowId);
            if (storageResult == null)
                return NotFound();

            var response = new SeatsListResponseContract(storageResult.MovieShowId, storageResult.Seats
                .Select(s => new SeatOfHall(
                    s.SeatId,
                    s.SeatNumber,
                    s.SeatType,
                    s.IsAvailable
                )).ToList());

            return Ok(response);
        }
    }

}
