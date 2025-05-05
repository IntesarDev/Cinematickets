namespace Cinematickets.Reservation.Api.Contracts;

public record PaymentStatusResponse(
    string Status,
    bool IsPaid,
    decimal Amount,
    string Description,
    string? TicketUrl
);

