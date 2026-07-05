using Microsoft.AspNetCore.Identity;

namespace AuthorizationServer.Utils;

public static class UserSeeder
{

    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();

        var manager =
            scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

        const string defaultEmail = "default@test.com";

        if (await manager.FindByEmailAsync(defaultEmail) != null) return;

        var user = new IdentityUser()
        {
            Email = defaultEmail,
            UserName = "default", 
        };

        await manager.CreateAsync(user, "Default123!");
    }

}