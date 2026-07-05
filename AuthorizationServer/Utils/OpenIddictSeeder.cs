using OpenIddict.Abstractions;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace AuthorizationServer.Utils;

public static class OpenIddictSeeder
{

    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();

        var manager =
            scope.ServiceProvider.GetRequiredService<IOpenIddictApplicationManager>();

        const string clientId = "mvc-client";

        if (await manager.FindByClientIdAsync(clientId) != null)
            return;

        var descriptor = new OpenIddictApplicationDescriptor
        {
            ClientId = clientId,
            ClientSecret = "client-secret-key",

            ClientType = ClientTypes.Confidential,
            ConsentType = ConsentTypes.Implicit,

            RedirectUris =
                {
                    new Uri("http://localhost:5098/signin-oidc")
                },

            PostLogoutRedirectUris =
                {
                    new Uri("http://localhost:5098/signout-callback-oidc")
                },

            Permissions =
                {
                    // endpoints
                    Permissions.Endpoints.Authorization,
                    Permissions.Endpoints.Token,

                    // grant types
                    Permissions.GrantTypes.AuthorizationCode,
                    Permissions.GrantTypes.RefreshToken,

                    // response types
                    Permissions.ResponseTypes.Code,

                    // scopes
                    Scopes.OpenId,
                    Scopes.OfflineAccess,
                    Permissions.Scopes.Profile,
                    Permissions.Prefixes.Scope + "resource_api"
                },
        };

        await manager.CreateAsync(descriptor);
    }

}