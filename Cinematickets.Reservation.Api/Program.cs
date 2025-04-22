using Cinematickets.Reservation.Api;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureReservations(builder);
builder.Services.AddHttpClient();// حتى اكدر ابعث طلبات  الى اي بي اي ثاني 
builder.Services.AddProblemDetails();
builder.Services.AddReservationServices();
builder.Services.AddReservationControllers();
builder.Services.AddReservationAddRateLimiter();
builder.Services.AddOpenApi();// للدكيومنتاسي



var app = builder.Build();
app.UseRateLimiter();
app.MapControllers();
app.MapOpenApi();// للدكيومنتاسي
app.MapScalarApiReference();
app.ReservationsEndpoints();

if (app.Environment.IsDevelopment())
    app.UseExceptionHandler("/error-development");
else
    app.UseExceptionHandler("/error");

app.Run();
