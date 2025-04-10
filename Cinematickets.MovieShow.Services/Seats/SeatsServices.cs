using System;
using Cinematickets.MovieShow.Api.Contracts;
using Cinematickets.MovieShow.Storage;
using Cinematickets.MovieShow.Storage.Contracts;
using Cinematickets.MovieShow.Storage.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Cinematickets.MovieShow.Services.Seats;

public interface ISeatsServices
{
    Task<SeatsListStorageContract?> GetSeatsOfShowAsync(int movieShowId);
}

public class SeatsServices(ISeatsRepository seatsRepository) : ISeatsServices
{
    public async Task<SeatsListStorageContract?> GetSeatsOfShowAsync(int movieShowId)
    {
        var result = await seatsRepository.GetSeatsWithAvailabilityAsync(movieShowId);
        return new SeatsListStorageContract(movieShowId, result);
    }
}


