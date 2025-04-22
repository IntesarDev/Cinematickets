using Cinematickets.Reservation.Api.Contracts;
using Cinematickets.Reservation.Storage;
using Cinematickets.Reservation.Storage.Contracts;
using Microsoft.Extensions.Configuration;
using Mollie.Api.Client;
using Mollie.Api.Models;
using Mollie.Api.Models.Payment;
using Mollie.Api.Models.Payment.Request;
using QuestPDF.Fluent;

namespace Cinematickets.Reservation.Service.PaymentService;

public interface IPaymentService
{
    Task<string> CreatePaymentAsync(string reservationQuoteId);
    Task<PaymentStatusResponse> GetPaymentStatusAsync(string paymentId);
    Task MoveReservationToPaidContainerAsync(string paymentId);
    byte[] GenerateTicketPdf(ReservationQuoteStorageContracts quote);
}

public class PaymentService( IReservationQuoteRepository quoteRepo, IReservationRepository reservationRepo,
                             ITicketBlobRepository blobRepo, IConfiguration configuration) : IPaymentService
{
    //دالة تنشىء عملية دفع
    public async Task<string> CreatePaymentAsync(string reservationQuoteId)
    {
        //شوفيلي معلومات الحجز المؤقت
        var quote = await quoteRepo.GetAsync(reservationQuoteId);

       //تبني "العميل" الي يحكي ويا مولي (شركة الدفع):
        var client = new PaymentClient(configuration["Mollie:ApiKey"]);

        //تبني طلب الدفع
        var paymentRequest = new PaymentRequest
        {
            Amount = new Amount(Currency.EUR, quote.TotalPrice),
            Description = $"🎬 Movie: {quote.MovieTitle} | 🏟️ Hall: {quote.CinemaHallName} | ⏰ Time: {quote.StartTime:dd/MM/yyyy HH:mm} | 💺 Seats: {string.Join(", ", quote.SeatPrices.Select(s => s.SeatNumber))} | 💰 Total: €{quote.TotalPrice:F2} | ID: {quote.id}",
            RedirectUrl = "https://www.google.com/"
        };

        //رسل الطلب لمولي  سويلي عملية دفع حقيقية 
        var payment = await client.CreatePaymentAsync(paymentRequest);
        Console.WriteLine("🔍 Payment ID: " + payment.Id);

        //ترجع رابط الدفع للزبون 
        return payment.Links.Checkout.Href;
    }

    
    //تفحص حالة الدفع (إذا المستخدم دفع فعليًا أو لا)
    public async Task<PaymentStatusResponse> GetPaymentStatusAsync(string paymentId)
    {
        try
        {
            var client = new PaymentClient(configuration["Mollie:ApiKey"]);
            // تفحص الدفع من مولي
            var payment = await client.GetPaymentAsync(paymentId);
            //تتأكد إذا تم الدفع فعلاً
            var status = payment.Status ?? "unknown";
            var isPaid = status == PaymentStatus.Paid;
            var amountStr = payment.Amount?.Value ?? "0";
            var description = payment.Description ?? "";
            var amount = decimal.TryParse(amountStr, out var result) ? result : 0;

            if (isPaid)
            {
                try
                {
                    //تحاول تطلع quoteId من الوصف
                    var quoteId = TryExtractQuoteIdFromDescription(description);
                    if (!string.IsNullOrWhiteSpace(quoteId))
                    {
                        //جيب تفاصيل الحجز المؤقت من كوسموس
                        var quote = await quoteRepo.GetAsync(quoteId);

                        //  إضافة الحجز إلى SQL
                        var movieShowId = quote.MovieShowId;
                        var seatIds = quote.SeatPrices.Select(s => s.SeatId).ToList();
                        await reservationRepo.MarkSeatsAsReservedAsync(quoteId, movieShowId, seatIds);

                        // توليد PDF
                        var pdf = GenerateTicketPdf(quote);

                        // رفعه إلى Blob
                        var blobName = $"Ticket_{quote.id}.pdf";
                        var pdfUrl = await blobRepo.UploadPdfAsync(blobName, pdf);

                        //  تعديل الوثيقة
                        var updatedQuote = quote with { TicketUrl = pdfUrl };

                        //  نقلها إلى الكونتينر الدائم
                        await quoteRepo.MoveToPaidContainerAsync(updatedQuote);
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

            return new PaymentStatusResponse(status, isPaid, amount, description);
        }
        catch (Exception ex)
        {
            throw new Exception($"Error while checking payment status: {ex.Message}");
        }
    }

    //هاي الدالة تنفذ كل شغل "نقل الحجز إلى الكونتينر الدائم
    public async Task MoveReservationToPaidContainerAsync(string paymentId)
    {
        var client = new PaymentClient(configuration["Mollie:ApiKey"]);
        //جيب حالة الدفع من Mollie
        var payment = await client.GetPaymentAsync(paymentId);
        
        //تتأكد إن الدفع ناجح
        if (payment.Status == PaymentStatus.Paid)
        {
            //تحاول تطلع الـ كووت ايدي من وصف الدفع
            var quoteId = TryExtractQuoteIdFromDescription(payment.Description ?? "");
            if (!string.IsNullOrEmpty(quoteId))
            {
                // تجيب معلومات الحجز من الكونتينر المؤقت
                var quote = await quoteRepo.GetAsync(quoteId);
                //تولد التذكرة بصيغة PDF
                var pdf = GenerateTicketPdf(quote);
                //ترفع التذكرة  وتحصل رابطها
                var blobName = $"Ticket_{quote.id}.pdf";
                var pdfUrl = await blobRepo.UploadPdfAsync(blobName, pdf);
                //تعدل الوثيقة وتضيف رابط التذكرة داخلها
                var updatedQuote = quote with { TicketUrl = pdfUrl };
                //تنقل الوثيقة من الكونتينر المؤقت إلى الدائم
                await quoteRepo.MoveToPaidContainerAsync(updatedQuote);
            }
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
