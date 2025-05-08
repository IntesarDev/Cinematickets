using Duende.IdentityServer.Models;

namespace Cinematickets.IdentityServer;

public static class Config
{
    public static IEnumerable<IdentityResource> IdentityResources =>
        new IdentityResource[]
        {
            new IdentityResources.OpenId()
        };

    public static IEnumerable<ApiScope> ApiScopes =>
        new ApiScope[]
            {
                new ApiScope(
                    //مو شرط يكون بنفس اسم المشروع
                    name: "cinematickets.movieshow.api.read",
                    // اللي راح ينعرض
                    displayName: "Cinematickets MovieShow Api Read Access"),
                new ApiScope(
                    name: "cinematickets.movieshow.api.write",
                    displayName: "Cinematickets MovieShow Api Write Access")

            };

    public static IEnumerable<Client> Clients =>
        new Client[]
            { 
                new Client{
                    ClientId = "postman-client",
                    AllowedGrantTypes = GrantTypes.ClientCredentials,
                    ClientSecrets = { new Secret("CinematicketsPostman".Sha256())},
                    AllowedScopes = { "cinematickets.movieshow.api.read", "cinematickets.movieshow.api.write" }
                },
                new Client{
                    ClientId = "reservation-api-client",
                    AllowedGrantTypes = GrantTypes.ClientCredentials,
                    ClientSecrets = { new Secret("CinematicketsReservation".Sha256())},
                    AllowedScopes = { "cinematickets.movieshow.api.read" }
                }
            };
}