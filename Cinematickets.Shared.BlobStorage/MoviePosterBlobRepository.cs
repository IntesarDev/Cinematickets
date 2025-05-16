using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Cinematickets.Reservation.Storage;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace Cinematickets.Shared.BlobStorage;

public interface IMoviePosterBlobRepository
{
    Task<string> UploadPosterAsync(string blobName, IFormFile file);
    Task DeletePosterByUrlAsync(string url);

}

public class MoviePosterBlobRepository(IOptions<BlobStorageOptions> options) : IMoviePosterBlobRepository
{
    public async Task<string> UploadPosterAsync(string posterNameInBlob, IFormFile file)
    {
        try
        {
            if (file == null || file.Length == 0)
                throw new Exception("The uploaded file is empty or missing.");

            BlobContainerClient container;
            try
            {
                container = GetPostersContainer();// هذا كونتينر البوسترات حصرا في البلوب
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to retrieve the posters container: {ex.Message}");
            }
            // جبنا رابط البوستر اللي سوتلنياه البلوب حتى بعدين نحفظه بالسكول
            BlobClient? blob = container.GetBlobClient(posterNameInBlob);

            try
            {
                // يقرأ الصورة اللي انطيناهياه ويحطها بمتغير من نوع ستريم
                using Stream? filrAsStream = file.OpenReadStream();
                // في هذا الرابط راح نرفع البوستر ولو جان اسم البوستر موجود بالفعل فنستبدل القديم بالجديد
                await blob.UploadAsync(filrAsStream, overwrite: true);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to upload the file to Azure Blob Storage: {ex.Message}");
            }
            
            return blob.Uri.ToString();
        }
        catch (Exception ex)
        {
            throw new Exception($"An error occurred while uploading the poster image: {ex.Message}");
        }
    }




    public async Task DeletePosterByUrlAsync(string url)
    {
        try
        {
            var container = GetPostersContainer();
            var blobName = Path.GetFileName(new Uri(url).AbsolutePath);
            var blob = container.GetBlobClient(blobName);
            await blob.DeleteIfExistsAsync();
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to delete the poster file: {ex.Message}");
        }
    }




    private BlobContainerClient GetPostersContainer()
    {
        var serviceClient = new BlobServiceClient(options.Value.ConnectionString);
        var container = serviceClient.GetBlobContainerClient(options.Value.PostersContainerName);

        if (container is null)
            throw new Exception("Could not obtain Azure Blob posters container.");

        return container;
    }
}
