using Cinematickets.Reservation.Storage.Contracts;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

public class TicketDocument(ReservationQuoteStorageContracts quote) : IDocument
{

    public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

    public void Compose(IDocumentContainer container)
    {
        container.Page(page =>
        {
            page.Size(PageSizes.A5);
            page.Margin(30);
            page.PageColor(Colors.White);
            page.DefaultTextStyle(x => x.FontSize(14).FontFamily("Arial"));

            page.Content()
                .Column(column =>
                {
                    column.Spacing(15);

                    column.Item().Text("🎟️ Cinema Ticket")
                        .FontSize(24).SemiBold().FontColor(Colors.Blue.Medium);

                    column.Item().Text($"🎬 Movie: {quote.MovieTitle}")
                        .FontSize(18).Bold();

                    column.Item().Row(row =>
                    {
                        row.RelativeItem().Text($"🏟️ Hall: {quote.CinemaHallName}");
                        row.RelativeItem().Text($"⏰ {quote.StartTime:dd/MM/yyyy HH:mm}");
                    });

                    column.Item().Text($"💰 Total Price: €{quote.TotalPrice:F2}")
                        .FontSize(16).Bold().FontColor(Colors.Green.Darken2);

                    column.Item().Text("💺 Seats:")
                        .FontSize(16).Bold().Underline();

                    foreach (var seat in quote.SeatPrices)
                    {
                        column.Item().Text($"- {seat.SeatNumber} ({seat.SeatType}) - €{seat.Price}")
                            .FontSize(14);
                    }

                    column.Item().PaddingTop(20).AlignCenter().Text("Enjoy your movie! 🍿")
                        .FontSize(16).Italic().FontColor(Colors.Grey.Darken2);
                });
        });
    }
}
