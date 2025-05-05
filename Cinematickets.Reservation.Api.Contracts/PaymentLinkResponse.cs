namespace Cinematickets.Reservation.Api.Contracts;

public record PaymentLinkResponse(string MolliePaymentUrl, string MolliePaymentId);
