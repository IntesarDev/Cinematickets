using Cinematickets.MovieShow.Storage;
using Microsoft.EntityFrameworkCore;
using Cinematickets.MovieShow.Services;
using Microsoft.Extensions.Options;
using Cinematickets.MovieShow.Storage.Repositories;
using Cinematickets.MovieShow.Services.Seats;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IMovieShowService, MovieShowService>();
builder.Services.AddScoped<IMovieShowRepository, MovieShowRepository>();
builder.Services.AddScoped<ISeatsRepository, SeatsRepository>();
builder.Services.AddScoped<ISeatsServices, SeatsServices>();

builder.Services.AddControllers()
    .AddJsonOptions(opt => {
    opt.JsonSerializerOptions.Converters.Add(
        new JsonStringEnumConverter()); 
    })
    .AddMvcOptions(options => {
        options.SuppressAsyncSuffixInActionNames = false; 
    });

builder.Services.AddDbContext<MovieShowDbContext>();

     
// var connectionString = builder.Configuration.GetConnectionString("MyConnectionString");
// builder.Services.AddDbContext<MovieShowDbContext>(options =>
//     options.UseSqlServer(connectionString));





var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
