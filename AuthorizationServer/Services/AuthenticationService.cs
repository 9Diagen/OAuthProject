using AuthorizationServer.Dtos;
using Microsoft.AspNetCore.Identity;

namespace AuthorizationServer.Services
{

    public class AuthenticationService(
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager
        ) : IAuthenticationService
    {
        public async Task<bool> LoginAsync(LoginRequestDto request)
        {
            var user = await userManager.FindByEmailAsync(request.Email);
            if (user == null) return false;

            var isLoggedIn = await userManager.CheckPasswordAsync(user, request.Password);
            if (!isLoggedIn) return false;

            await signInManager.SignInAsync(user, isPersistent: true);

            return true;
        }
    }
}