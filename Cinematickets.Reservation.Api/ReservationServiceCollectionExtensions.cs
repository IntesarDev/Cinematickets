using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Cinematickets.MovieShow.Storage;
using Cinematickets.Reservation.Api.Contracts;
using Cinematickets.Reservation.Service;
using Cinematickets.Reservation.Service.PaymentService;
using Cinematickets.Reservation.Storage;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Infrastructure;

namespace Cinematickets.Reservation.Api;

public static class ReservationServiceCollectionExtensions
{
    //================================================================================================================
    public static IServiceCollection AddReservationServices(this IServiceCollection services)
    {
        services.AddScoped<IReservationQuoteRepository, ReservationQuoteRepository>();
        services.AddScoped<IReservationRepository, ReservationRepository>();
        services.AddScoped<IReservationQuoteService, ReservationQuoteService>();
        services.AddScoped<ITicketBlobRepository, TicketBlobRepository>();
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddDbContext<MovieShowDbContext>();

        return services;
    }
    //================================================================================================================
    public static IServiceCollection AddReservationAddRateLimiter(this IServiceCollection services)
    {
        services.AddRateLimiter(_ => _.AddFixedWindowLimiter(
            policyName: "Reservation-limiter", options =>
            {
                options.PermitLimit = 3;
                options.Window = TimeSpan.FromSeconds(10);
                options.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                options.QueueLimit = 0;
            }));
        return services;
    }
    //================================================================================================================
    public static IServiceCollection AddReservationControllers(this IServiceCollection services)
    {
        services.AddControllers()
            .AddJsonOptions(opt =>
            {
                opt.JsonSerializerOptions.Converters.Add(
                    new JsonStringEnumConverter());
            })
            .AddMvcOptions(options =>
            {
                options.SuppressAsyncSuffixInActionNames = false;
            });

        return services;
    }
    //================================================================================================================
    public static IServiceCollection ConfigureReservations(this IServiceCollection services, WebApplicationBuilder builder)
    {
        //====================
        // sql ConnectionString
        builder.Services.AddDbContext<MovieShowDbContext>(options => options.UseSqlServer(
            builder.Configuration.GetConnectionString("AzureSQLConnectionString")));
        //====================
        //cosmos
        builder.Services.Configure<ReservationQuoteRepositoryOptions>(
            builder.Configuration.GetSection(nameof(ReservationQuoteRepositoryOptions)));
        //====================
        //blob
        builder.Services.Configure<BlobStorageOptions>(
            builder.Configuration.GetSection(nameof(BlobStorageOptions)));
        //====================
        //QuestPDF License
        QuestPDF.Settings.License = LicenseType.Community;
        //====================
        return services;
    }
    //================================================================================================================
    public static WebApplication ReservationsEndpoints(this WebApplication app)
    {
        // إنشاء الحجز المؤقت مع فحص المقاعد
        app.MapPost("/api/reservations/quote", async Task<Results<Created<ReservationQuoteResponseContract>, BadRequest<string>>> (
            [FromBody] ReservationQuoteRequestContract request,
            IReservationQuoteService service) =>
        {
            try
            {
                ReservationQuoteResponseContract? response = await service.CreateReservationQuoteAsync(request);
                return TypedResults.Created("/api/reservations/quote/" + response.TotalPrice, response);
            }
            catch (Exception ex)
            {
                return TypedResults.BadRequest($"An error occurred while creating the reservation quote {ex.Message}");
            }
        }).RequireRateLimiting("Reservation-limiter");
        //============================================
        //  إنشاء الدفع
        app.MapPost("/api/payments/{reservationQuoteId}", async (
        string reservationQuoteId,
        IPaymentService paymentService) =>
        {
            try
            {
                var paymentLink = await paymentService.CreatePaymentAsync(reservationQuoteId);
                return Results.Ok(paymentLink);
            }
            catch (Exception ex)
            {
                return Results.BadRequest($"Failed to create payment link: {ex.Message}");
            }
        }).RequireRateLimiting("Reservation-limiter");

        //============================================
        //  التحقق من الدفع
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
                return Results.BadRequest($"Error while checking payment status: {ex.Message}");
            }
        });
        //============================================
        app.UseExceptionHandler("/error");

        if (app.Environment.IsDevelopment())
        {
            app.Map("/error-development", (HttpContext http) =>
            {
                var feature = http.Features.Get<IExceptionHandlerFeature>();
                var exception = feature?.Error;

                return Results.Problem(
                    detail: exception?.InnerException?.ToString() ?? exception?.StackTrace,
                    title: exception?.Message
                );
            });
        }
        else
        {
            app.Map("/error", (HttpContext http) =>
            {
                var feature = http.Features.Get<IExceptionHandlerFeature>();
                var exception = feature?.Error;

                return Results.Problem(
                    title: exception?.Message,
                    detail: exception?.InnerException?.Message ?? "An unexpected error occurred."
                );
            });
        }
        //================================================================================================================

        return app;
    }
}