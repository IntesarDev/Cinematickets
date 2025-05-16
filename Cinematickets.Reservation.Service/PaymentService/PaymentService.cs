using System.Net;
using Cinematickets.Reservation.Api.Contracts;
using Cinematickets.Reservation.Storage;
using Cinematickets.Reservation.Storage.Contracts;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Configuration;
using Mollie.Api.Client;
using Mollie.Api.Models;
using Mollie.Api.Models.Payment;
using Mollie.Api.Models.Payment.Request;
using Mollie.Api.Models.Payment.Response;
using QuestPDF.Fluent;

namespace Cinematickets.Reservation.Service.PaymentService;

public interface IPaymentService
{
    Task<PaymentLinkResponse> CreatePaymentAsync(string reservationQuoteId);
    Task<PaymentStatusResponse> GetPaymentStatusAsync(string paymentId);
    byte[] GenerateTicketPdf(ReservationQuoteStorageContracts quote);
}

public class PaymentService(IReservationQuoteRepository cosmosRepo, IReservationRepository sqlRepo,
ITicketBlobRepository blobRepo, IConfiguration configuration) : IPaymentService
{
    //دالة تنشىء عملية دفع
    public async Task<PaymentLinkResponse> CreatePaymentAsync(string reservationQuoteId)
    {
        //شوفيلي معلومات الحجز المؤقت
        ReservationQuoteStorageContracts? quote = await cosmosRepo.GetAsync(reservationQuoteId);
        if (quote is null)
        {
            throw new Exception($"Reservation quote with ID '{reservationQuoteId}' was not found.");
        }

        //تبني "العميل" الي يحكي ويا مولي (شركة الدفع):
        PaymentClient? client = new PaymentClient(configuration["Mollie:ApiKey"]);

        //تبني طلب الدفع
        PaymentRequest? paymentRequest = new PaymentRequest
        {
            Amount = new Amount(Currency.EUR, quote.TotalPrice),
            Description = $"🎬 Movie: {quote.MovieTitle} | 🏟️ Hall: {quote.CinemaHallName} | ⏰ Time: {quote.StartTime:dd/MM/yyyy HH:mm} | 💺 Seats: {string.Join(", ", quote.SeatPrices.Select(s => s.SeatNumber))} | 💰 Total: €{quote.TotalPrice:F2} | ID: {quote.id}",
            RedirectUrl = configuration["Frontend:RedirectUrl"]
        };

        //ابدأ العمليه
        PaymentResponse? payment = await client.CreatePaymentAsync(paymentRequest);

        //ترجع رابط الدفع للزبون 
        return new PaymentLinkResponse(payment.Links.Checkout.Href, payment.Id);
    }


    //تفحص حالة الدفع (إذا المستخدم دفع فعليًا أو لا)
    public async Task<PaymentStatusResponse> GetPaymentStatusAsync(string paymentId)
    {
        try
        {
            PaymentClient? client = new PaymentClient(configuration["Mollie:ApiKey"]);
            PaymentResponse? payment = await client.GetPaymentAsync(paymentId);

            string? status = payment.Status ?? "unknown";
            bool isPaid = status == PaymentStatus.Paid;
            string? amountStr = payment.Amount?.Value ?? "0";
            string? description = payment.Description ?? "";
            decimal amount = decimal.TryParse(amountStr, out var result) ? result : 0m;

            string? ticketUrl = null; // متغير لحفظ رابط التذكرة

            if (isPaid)
            {
                try
                {
                    string? quoteId = TryExtractQuoteIdFromDescription(description);
                    if (!string.IsNullOrWhiteSpace(quoteId))
                    {
                        //==================
                        //نجيب الكووت من التمبرري كوزموس
                        ReservationQuoteStorageContracts? quote = await cosmosRepo.GetAsync(quoteId);
                        //==================
                        // نضيف الكراسي المحجوزة لجدول الحجوزات في السكول
                        int movieShowId = quote.MovieShowId;
                        List<int>? seatIds = quote.SeatPrices.Select(s => s.SeatId).ToList();
                        await sqlRepo.MarkSeatsAsReservedAsync(quoteId, movieShowId, seatIds);
                        //=================
                        byte[]? pdf = GenerateTicketPdf(quote);
                        string? pdfNameInBlob = $"Ticket_{quote.id}.pdf";
                        string? pdfUrl = await blobRepo.UploadPdfAsync(pdfNameInBlob, pdf);
                        //=================
                        ReservationQuoteStorageContracts? updatedQuote = quote with { TicketUrl = pdfUrl };
                        await cosmosRepo.MoveToPaidContainerAsync(updatedQuote);

                        ticketUrl = updatedQuote.TicketUrl; // حفظ رابط التذكرة
                    }
                    else
                    {
                        throw new Exception("Quote ID was not found in the payment description.");
                    }
                }

                catch (Exception innerEx)
                {
                    throw new Exception($"Payment is marked as paid, but failed to process reservation: {innerEx.Message}");
                }
            }

            return new PaymentStatusResponse(status, isPaid, amount, description, ticketUrl);
        }
        catch (Exception ex)
        {
            throw new Exception($"Error while checking payment status: {ex.Message}");
        }
    }

    //هذه الدالة تستخرج الايدي مال الحجز المعني من الوصف
    //هذا الوصف نبعثه لمولي، وبعدين من يرجعلنا مولي ويكول "الدفع نجح"، إحنا نريد نعرف هذا الدفع لأي حجز يرجع.
    private string? TryExtractQuoteIdFromDescription(string description)
    {
        var marker = "| ID:";
        var index = description.IndexOf(marker);
        return index != -1 ? description[(index + marker.Length)..].Trim() : null;
    }

    //تولّد ملف PDF للتذكرة
    public byte[] GenerateTicketPdf(ReservationQuoteStorageContracts quote)
    {
        var document = new TicketDocument(quote);
        return document.GeneratePdf();
    }
}
