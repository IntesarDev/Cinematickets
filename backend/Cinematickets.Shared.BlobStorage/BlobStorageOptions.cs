namespace Cinematickets.Reservation.Storage;

public class BlobStorageOptions
{
    public string? ConnectionString { get; set; }
    public string? PostersContainerName { get; set; }
    public string? TicketsContainerName { get; set; }
}
