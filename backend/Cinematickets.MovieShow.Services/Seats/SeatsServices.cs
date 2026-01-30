using Cinematickets.MovieShow.Api.Contracts;
using Cinematickets.MovieShow.Storage.Contracts;
using Cinematickets.MovieShow.Storage.Repositories;

namespace Cinematickets.MovieShow.Services.Seats;

public interface ISeatsServices
{
    Task<SeatsListResponseContract?> GetSeatsOfShowAsync(int movieShowId);
}

public class SeatsServices(ISeatsRepository seatsRepository) : ISeatsServices
{
    public async Task<SeatsListResponseContract?> GetSeatsOfShowAsync(int movieShowId)
    {
        List<ASeatStorage>? result = await seatsRepository.GetSeatsWithAvailabilityAsync(movieShowId);

        if (result is null)
            throw new Exception($"No movie show found with ID {movieShowId}.");

        var seatsAsStorage = new SeatsListStorageContract(movieShowId, result);
        return new SeatsListResponseContract(
            seatsAsStorage.MovieShowId,
            seatsAsStorage.Seats.Select(s => new ASeat(
                s.SeatId,
                s.SeatNumber,
                s.SeatType,
                s.IsAvailable
            )).ToList()
        );
    }
}


