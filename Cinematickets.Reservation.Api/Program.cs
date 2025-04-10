using System.Text.Json.Serialization;
using Cinematickets.MovieShow.Storage;
using Cinematickets.Reservation.Api.Contracts;
using Cinematickets.Reservation.Service;
using Cinematickets.Reservation.Service.PaymentService;
using Cinematickets.Reservation.Storage;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Configure settings
builder.Services.Configure<ReservationQuoteRepositoryOptions>(
    builder.Configuration.GetSection(nameof(ReservationQuoteRepositoryOptions)));

builder.Services.Configure<BlobStorageOptions>(
    builder.Configuration.GetSection(nameof(BlobStorageOptions)));

builder.Services.AddHttpClient();
builder.Services.AddProblemDetails();

builder.Services.AddScoped<IReservationQuoteRepository, ReservationQuoteRepository>();
builder.Services.AddScoped<IReservationRepository, ReservationRepository>();
builder.Services.AddScoped<IReservationQuoteService, ReservationQuoteService>();
builder.Services.AddScoped<ITicketBlobRepository, TicketBlobRepository>();
builder.Services.AddScoped<IPaymentService, PaymentService>();

builder.Services.AddDbContext<MovieShowDbContext>();

QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

builder.Services.AddSwaggerGen();

builder.Services.AddControllers()
    .AddJsonOptions(opt =>
    {
        opt.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    })
    .AddMvcOptions(options =>
    {
        options.SuppressAsyncSuffixInActionNames = false;
    });

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// 🟢 إنشاء الحجز المؤقت مع فحص المقاعد
app.MapPost("/api/reservations/quote", async Task<Results<Created<ReservationQuoteResponseContract>, BadRequest<string>>> (
    [FromBody] ReservationQuoteRequestContract request,
    IReservationQuoteService service) =>
{
    try
    {
        var response = await service.CreateReservationQuoteAsync(request);
        return TypedResults.Created("/api/reservations/quote/" + response.TotalPrice, response);
    }
    catch (Exception ex)
    {
        return TypedResults.BadRequest($"حدث خطأ أثناء إنشاء الحجز المؤقت: {ex.Message}");
    }
});

// 🟢 إنشاء الدفع
app.MapPost("/api/payments", async (
    string reservationQuoteId,
    IPaymentService paymentService) =>
{
    var paymentLink = await paymentService.CreatePaymentAsync(reservationQuoteId);
    return Results.Ok(paymentLink);
});

// 🟢 التحقق من الدفع
app.MapGet("/api/payments/{paymentId}", async (
    string paymentId,
    IPaymentService paymentService) =>
{
    try
    {
        var result = await paymentService.GetPaymentStatusAsync(paymentId);
        return Results.Ok(result);
    }
    catch (Exception ex)
    {
        return Results.Problem($"Error while checking payment status: {ex.Message}");
    }
});

app.Run();
