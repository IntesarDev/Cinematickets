using Cinematickets.MovieShow.Api;
using Scalar.AspNetCore;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMovieShowsServices();
builder.Services.AddMovieShowsAddRateLimiter();
builder.Services.AddMovieShowsControllers();
builder.Services.AddOpenApi();
builder.Services.AddMovieShowsConfigure(builder);
builder.Services.AddDatabaseDeveloperPageExceptionFilter(); //تضيف صفحة أخطاء خاصة بالمطورين، تعرض تفاصيل أوضح إذا صار خطأ يخص قاعدة البيانات أثناء التطوير


builder.Services.AddAuthentication()
    .AddJwtBearer(options =>
    {
        var authority = builder.Configuration.GetValue<string>("IdentityHost") ?? throw new Exception("Authority not configured.");
        options.Authority = authority;
        options.TokenValidationParameters.ValidateAudience = false;
    });
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("ReadPolicy", policy =>
        {
            policy.RequireAuthenticatedUser();
            policy.RequireClaim("scope", "cinematickets.movieshow.api.read");
        })
    .AddPolicy("WritePolicy", policy =>
        {
            policy.RequireAuthenticatedUser();
            policy.RequireClaim("scope", "cinematickets.movieshow.api.write");
        });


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
