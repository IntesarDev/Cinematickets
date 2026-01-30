using System.Security.Claims;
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
         options.UseSqlServer(connectionString, sql => sql.MigrationsAssembly(typeof(Program).Assembly.GetName().Name)
                     .MigrationsHistoryTable("__MyMigrationsHistory", "identityusersMap")));

        builder.Services.AddIdentity<CinematiketsUser, IdentityRole>()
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
        SeedAdminUser(app);
        AddRegularUser(app);
        AddRegularUser2(app);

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

        // ✅ إضافة الكلاينتات إذا كانت غير موجودة
        foreach (var client in Config.Clients)
        {
            if (!context.Clients.Any(c => c.ClientId == client.ClientId))
                context.Clients.Add(client.ToEntity());
        }
        context.SaveChanges();

        // ✅ إضافة Identity Resources إذا كانت غير موجودة
        foreach (var resource in Config.IdentityResources)
        {
            if (!context.IdentityResources.Any(r => r.Name == resource.Name))
                context.IdentityResources.Add(resource.ToEntity());
        }
        context.SaveChanges();

        // ✅ إضافة API Scopes إذا كانت غير موجودة
        foreach (var scope in Config.ApiScopes)
        {
            if (!context.ApiScopes.Any(s => s.Name == scope.Name))
                context.ApiScopes.Add(scope.ToEntity());
        }
        context.SaveChanges();
    }
    private static void SeedAdminUser(IApplicationBuilder app)
    {
        using var serviceScope = app.ApplicationServices.CreateScope();
        var userManager = serviceScope.ServiceProvider.GetRequiredService<UserManager<CinematiketsUser>>();

        var adminEmail = "intesar.alnasralla@student.hogent.be";
        var adminUserName = "intesarAsAdmin";

        var existingUser = userManager.FindByNameAsync(adminUserName).Result;
        if (existingUser is not null) return;

        var admin = new CinematiketsUser
        {
            UserName = adminUserName,
            Email = adminEmail,
            EmailConfirmed = true,
            UserRoleType = "Admin"
        };

        var result = userManager.CreateAsync(admin, "Intesar93!").Result;
        if (!result.Succeeded)
            throw new Exception("Failed to create admin: " + string.Join(", ", result.Errors.Select(e => e.Description)));

        userManager.AddClaimAsync(admin, new Claim("role", "Admin")).Wait();
    }
    private static void AddRegularUser(IApplicationBuilder app)
    {
        using var serviceScope = app.ApplicationServices.CreateScope();
        var userManager = serviceScope.ServiceProvider.GetRequiredService<UserManager<CinematiketsUser>>();

        var userEmail = "intesar.user@student.hogent.be";
        var userName = "intesarAsUser";

        var existingUser = userManager.FindByNameAsync(userName).Result;
        if (existingUser is not null) return;

        var user = new CinematiketsUser
        {
            UserName = userName,
            Email = userEmail,
            EmailConfirmed = true,
            UserRoleType = "User" // ← مستخدم عادي
        };

        var result = userManager.CreateAsync(user, "Intesar93!").Result;
        if (!result.Succeeded)
            throw new Exception("Failed to create user: " + string.Join(", ", result.Errors.Select(e => e.Description)));

        userManager.AddClaimAsync(user, new Claim("role", "User")).Wait();
    }
     private static void AddRegularUser2(IApplicationBuilder app)
    {
        using var serviceScope = app.ApplicationServices.CreateScope();
        var userManager = serviceScope.ServiceProvider.GetRequiredService<UserManager<CinematiketsUser>>();

        var userEmail = "intesar.user@student.be";
        var userName = "intesarAsUser2";

        var existingUser = userManager.FindByNameAsync(userName).Result;
        if (existingUser is not null) return;

        var user = new CinematiketsUser
        {
            UserName = userName,
            Email = userEmail,
            EmailConfirmed = true,
            UserRoleType = "User" // ← مستخدم عادي
        };

        var result = userManager.CreateAsync(user, "Intesar93!").Result;
        if (!result.Succeeded)
            throw new Exception("Failed to create user: " + string.Join(", ", result.Errors.Select(e => e.Description)));

        userManager.AddClaimAsync(user, new Claim("name", user.UserName)).Wait();
        userManager.AddClaimAsync(user, new Claim("role", "User")).Wait();
    }
}
