using Cinematickets.IdentityServer.Users;
using Duende.IdentityServer.EntityFramework.DbContexts;
using Duende.IdentityServer.EntityFramework.Mappers;
using FoodApp.IdentityServer.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace Cinematickets.IdentityServer;

internal static class HostingExtensions
{
    public static WebApplication ConfigureServices(this WebApplicationBuilder builder)
    {
        // uncomment if you want to add a UI
        builder.Services.AddRazorPages();

        var connectionString = builder.Configuration.GetConnectionString("AzureSQLConnectionString");



        builder.Services.AddDbContext<UserDbContext>(options =>
         options.UseSqlServer( connectionString,sql => sql.MigrationsAssembly(typeof(Program).Assembly.GetName().Name)
                     .MigrationsHistoryTable( "__MyMigrationsHistory","identityusersMap")));

        builder.Services.AddIdentity<CinematiketsUser , IdentityRole>()
            .AddEntityFrameworkStores<UserDbContext>()
            .AddDefaultTokenProviders();

        builder.Services.AddIdentityServer(options =>
            {
                options.EmitStaticAudienceClaim = true;
            })
           .AddConfigurationStore(options =>
            {
                options.DefaultSchema = "identityServerMap";
                options.ConfigureDbContext = b => b.UseSqlServer(connectionString, sql => sql.MigrationsAssembly(
                typeof(Program).Assembly.GetName().Name).MigrationsHistoryTable("__MyMigrationsHistory", "identityServerMap"));
            })

            .AddAspNetIdentity<CinematiketsUser>();

        return builder.Build();
    }

    public static WebApplication ConfigurePipeline(this WebApplication app)
    {
        app.UseSerilogRequestLogging();
        InitializeDatabase(app); // استدعيت هاي الدالة حتى الايدنتتي يقره الكلاينتس الموجودين بالكونفخ

        if (app.Environment.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        // uncomment if you want to add a UI
        app.UseStaticFiles();
        app.UseRouting();

        app.UseIdentityServer();

        // uncomment if you want to add a UI
        app.UseAuthorization();
        app.MapRazorPages().RequireAuthorization();

        return app;
    }
    private static void InitializeDatabase(IApplicationBuilder app)
    {
        using var serviceScope = app.ApplicationServices
            .GetService<IServiceScopeFactory>()!.CreateScope();
        var context = serviceScope.ServiceProvider
            .GetRequiredService<ConfigurationDbContext>();

        if (!context.Clients.Any())
        {
            foreach (var client in Config.Clients)
                context.Clients.Add(client.ToEntity());
            context.SaveChanges();
        }

        if (!context.IdentityResources.Any())
        {
            foreach (var resource in Config.IdentityResources)
                context.IdentityResources.Add(resource.ToEntity());
            context.SaveChanges();
        }

        if (!context.ApiScopes.Any())
        {
            foreach (var resource in Config.ApiScopes)
                context.ApiScopes.Add(resource.ToEntity());
            context.SaveChanges();
        }
    }
}
