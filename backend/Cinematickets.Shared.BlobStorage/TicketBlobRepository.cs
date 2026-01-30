using Azure.Storage.Blobs;
using Microsoft.Extensions.Options;

namespace Cinematickets.Reservation.Storage;

public interface ITicketBlobRepository
{
    Task<string> UploadPdfAsync(string blobName, byte[] content);
}

public class TicketBlobRepository(IOptions<BlobStorageOptions> options) : ITicketBlobRepository
{
    public async Task<string> UploadPdfAsync(string blobName, byte[] content)
    {
        var container = GetTicketsContainer();

        var blobClient = container.GetBlobClient(blobName);
        using MemoryStream? stream = new MemoryStream(content);

        await blobClient.UploadAsync(stream, overwrite: true);

        return blobClient.Uri.ToString(); // نرجع الرابط المباشر للملف
    }

    private BlobContainerClient GetTicketsContainer()
    {
        var serviceClient = new BlobServiceClient(options.Value.ConnectionString);
        var container = serviceClient.GetBlobContainerClient(options.Value.TicketsContainerName);

        if (container == null)
            throw new Exception("Could not obtain Azure Blob tickets container.");

        return container;
    }
}
