using System;

namespace Cinematickets.Reservation.Storage;

public class ReservationQuoteRepositoryOptions
{
    public string? Connectionstring { get; set; }
    public string? DatabaseName { get; set; }
    public string? TemporaryContainerName { get; set; }
    public string? PaidContainerName { get; set; }
}

