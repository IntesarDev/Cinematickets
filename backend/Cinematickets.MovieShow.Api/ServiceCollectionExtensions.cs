using System;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Cinematickets.MovieShow.Services;
using Cinematickets.MovieShow.Services.Movies;
using Cinematickets.MovieShow.Services.Seats;
using Cinematickets.MovieShow.Storage;
using Cinematickets.MovieShow.Storage.Repositories;
using Cinematickets.Reservation.Storage;
using Cinematickets.Shared.BlobStorage;
using Cinematickets.Shared.SqlStorage.Repositories;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;

namespace Cinematickets.MovieShow.Api;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddMovieShowsServices(this IServiceCollection services)
    {
        services.AddScoped<IMovieShowService, MovieShowService>();
        services.AddScoped<IMovieShowRepository, MovieShowRepository>();
        //=========
        services.AddScoped<ISeatsRepository, SeatsRepository>();
        services.AddScoped<ISeatsServices, SeatsServices>();
        //=========
        services.AddScoped<IMovieRepository, MovieRepository>();
        services.AddScoped<IMovieService, MovieService>();
        services.AddScoped<IMoviePosterBlobRepository, MoviePosterBlobRepository>();
        //=========
        services.AddDbContext<MovieShowDbContext>();
        //=========
        return services;
    }
    public static IServiceCollection AddMovieShowsAddRateLimiter(this IServiceCollection services)
    {
        services.AddRateLimiter(_ => _.AddFixedWindowLimiter(
            policyName: "movieshows-limiter", options =>
            {
                options.PermitLimit = 3;
                options.Window = TimeSpan.FromSeconds(10);
                options.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                options.QueueLimit = 0;
            }));
        return services;
    }
    public static IServiceCollection AddMovieShowsControllers(this IServiceCollection services)
    {
        // علمود يحول الجيسن الى سترنج
        services.AddControllers()
            .AddJsonOptions(opt =>
            {
                opt.JsonSerializerOptions.Converters.Add(
                    new JsonStringEnumConverter());
            })
            //دوال تحتوي على كلمة اسنك
            .AddMvcOptions(options =>
            {
                options.SuppressAsyncSuffixInActionNames = false;
            });
        return services;
    }
    public static IServiceCollection AddMovieShowsConfigure(this IServiceCollection services, WebApplicationBuilder builder)
    {
        //==========================
        //blob ConnectionString
        services.Configure<BlobStorageOptions>(builder.Configuration.GetSection(nameof(BlobStorageOptions)));
        //==========================
        // sql ConnectionString
        builder.Services.AddDbContext<MovieShowDbContext>(options => options.UseSqlServer(
            builder.Configuration.GetConnectionString("AzureSQLConnectionString")));
        //==========================
        return services;
    }

    public static IServiceCollection AddAuthenticationAndAuthorization(this IServiceCollection services, IConfiguration config)
    {
        var authority = config.GetValue<string>("IdentityHost")
                     ?? throw new Exception("Authority not configured.");

        services.AddAuthentication()
            .AddJwtBearer(options =>
            {
                options.Authority = authority;
                options.TokenValidationParameters.ValidateAudience = false;
            });

        services.AddAuthorizationBuilder()
            .AddPolicy("WritePolicy", policy =>
            {
                policy.RequireAuthenticatedUser();
                policy.RequireClaim("scope", "cinematickets.movieshow.api.write");
            });

        return services;
    }


}
