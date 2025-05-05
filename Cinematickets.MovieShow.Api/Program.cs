using Cinematickets.MovieShow.Api;
using Scalar.AspNetCore;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMovieShowsServices();
builder.Services.AddMovieShowsAddRateLimiter();
builder.Services.AddMovieShowsControllers();
builder.Services.AddOpenApi();
builder.Services.AddMovieShowsConfigure(builder);
builder.Services.AddDatabaseDeveloperPageExceptionFilter(); //تضيف صفحة أخطاء خاصة بالمطورين، تعرض تفاصيل أوضح إذا صار خطأ يخص قاعدة البيانات أثناء التطوير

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
