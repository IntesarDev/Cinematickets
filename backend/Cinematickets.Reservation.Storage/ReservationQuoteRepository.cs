using Cinematickets.Reservation.Storage.Contracts;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Options;
using System.Linq;

namespace Cinematickets.Reservation.Storage;

public interface IReservationQuoteRepository
{
    Task<ReservationQuoteStorageContracts> CreateAsync(ReservationQuoteStorageContracts reservationQuoteStorageContracts);
    Task<ReservationQuoteStorageContracts?> GetAsync(string id);
    Task MoveToPaidContainerAsync(ReservationQuoteStorageContracts quote);
    Task<bool> AreSeatsTemporarilyReservedAsync(int movieShowId, List<int> seatIds); // مضافة حديثاً
}

public class ReservationQuoteRepository(IOptions<ReservationQuoteRepositoryOptions> options) : IReservationQuoteRepository
{
    public async Task<ReservationQuoteStorageContracts> CreateAsync(ReservationQuoteStorageContracts reservationQuoteStorageContracts)
    {
        var itemResponse = GetTemporaryCosmosContainer().CreateItemAsync(
            item: reservationQuoteStorageContracts,
            partitionKey: new PartitionKey(reservationQuoteStorageContracts.id)
        );
        return (await itemResponse).Resource;
    }

    public async Task<ReservationQuoteStorageContracts?> GetAsync(string id)
    {
        Task<ItemResponse<ReservationQuoteStorageContracts>>? itemResponse = GetTemporaryCosmosContainer()
            .ReadItemAsync<ReservationQuoteStorageContracts>(
                id: id,
                partitionKey: new PartitionKey(id)
            );
        return (await itemResponse).Resource;
    }

    public async Task MoveToPaidContainerAsync(ReservationQuoteStorageContracts quote)
    {
        // 1. نضيفها إلى الكونتينر المدفوع
        var paidContainer = GetPaidCosmosContainer();
        await paidContainer.CreateItemAsync(quote, new PartitionKey(quote.id));

        // 2. نحذفها من الكونتينر المؤقت
        var tempContainer = GetTemporaryCosmosContainer();
        await tempContainer.DeleteItemAsync<ReservationQuoteStorageContracts>(
            id: quote.id,
            partitionKey: new PartitionKey(quote.id)
        );
    }

    public async Task<bool> AreSeatsTemporarilyReservedAsync(int movieShowId, List<int> seatIds)
    {
        var container = GetTemporaryCosmosContainer();

        QueryDefinition? query = new QueryDefinition(
            "SELECT VALUE COUNT(1) FROM c WHERE c.MovieShowId = @movieShowId AND " +
            "EXISTS (SELECT VALUE s FROM s IN c.SeatPrices WHERE ARRAY_CONTAINS(@seatIds, s.SeatId))"
        )
        .WithParameter("@movieShowId", movieShowId)
        .WithParameter("@seatIds", seatIds);

        using FeedIterator<int>? iterator = container.GetItemQueryIterator<int>(query);
        FeedResponse<int>? result = await iterator.ReadNextAsync();

        return result.Resource.FirstOrDefault() > 0;
    }

    private Container GetTemporaryCosmosContainer()
    {
        var client = new CosmosClient(options.Value.Connectionstring);
        var database = client.GetDatabase(options.Value.DatabaseName);
        var container = database.GetContainer(options.Value.TemporaryContainerName);

        if (container is null)
            throw new Exception("Could not obtain cosmos Temporary container.");

        return container;
    }

    private Container GetPaidCosmosContainer()
    {
        var client = new CosmosClient(options.Value.Connectionstring);
        var database = client.GetDatabase(options.Value.DatabaseName);
        var container = database.GetContainer(options.Value.PaidContainerName);

        if (container is null)
            throw new Exception("Could not obtain paid cosmos Paid container.");

        return container;
    }
}
