using Duende.IdentityServer;
using Duende.IdentityServer.Models;

namespace Cinematickets.IdentityServer;

public static class Config
{
    public static IEnumerable<IdentityResource> IdentityResources =>
        new IdentityResource[]
        {
            new IdentityResources.OpenId(),
            new IdentityResources.Profile(),
            new IdentityResource("roles", "User roles", new[] { "role" })


        };

    public static IEnumerable<ApiScope> ApiScopes =>
        new ApiScope[]
            {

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
                    AllowedScopes = {"cinematickets.movieshow.api.write" }
                },
                new Client
                {
                    ClientId = "react-frontend-client",
                    ClientName = "React Frontend",
                    AllowedGrantTypes = GrantTypes.Code,
                    RequirePkce = true,
                    RequireClientSecret = false, // لأن React ما يخزن أسرار
                       AlwaysIncludeUserClaimsInIdToken = true,
                    // أو إذا تستخدم access token:
                    AccessTokenType = AccessTokenType.Jwt,
   

                    RedirectUris = { "http://localhost:5173/callback" },
                    PostLogoutRedirectUris = { "http://localhost:5173/" },
                    AllowedCorsOrigins = { "http://localhost:5173" },

                    AllowedScopes = {
                        IdentityServerConstants.StandardScopes.OpenId,
                        IdentityServerConstants.StandardScopes.Profile,"roles",
                        "cinematickets.movieshow.api.write"
                    },

                    AllowAccessTokensViaBrowser = true
                }

            };
}