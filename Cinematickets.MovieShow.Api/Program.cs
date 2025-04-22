using Cinematickets.MovieShow.Api;
using Scalar.AspNetCore;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMovieShowsServices();
builder.Services.AddMovieShowsAddRateLimiter();//بعدج ما ضايفه اللمتر لهذا الاي بي اي
builder.Services.AddMovieShowsControllers();
builder.Services.AddOpenApi();
builder.Services.AddDatabaseDeveloperPageExceptionFilter();
builder.Services.AddMovieShowsConfigure(builder);

// var connectionString = builder.Configuration.GetConnectionString("MyConnectionString");
// builder.Services.AddDbContext<MovieShowDbContext>(options =>
//     options.UseSqlServer(connectionString));



var app = builder.Build();
app.UseRateLimiter();
app.MapControllers();
app.MapOpenApi();
app.MapScalarApiReference();

if (app.Environment.IsDevelopment())
    app.UseExceptionHandler("/error-development");
else
    app.UseExceptionHandler("/error");
    
app.Run();
