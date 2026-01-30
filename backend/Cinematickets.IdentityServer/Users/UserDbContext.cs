using System;
using Cinematickets.IdentityServer.Users;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FoodApp.IdentityServer.Users;

public class UserDbContext : IdentityDbContext<CinematiketsUser> 
{
    public UserDbContext(DbContextOptions<UserDbContext> options): base(options)
    {
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.HasDefaultSchema("identityusersMap");
    }
}
