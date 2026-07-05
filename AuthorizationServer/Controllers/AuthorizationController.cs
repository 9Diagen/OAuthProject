using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using OpenIddict.Abstractions;
using OpenIddict.Server.AspNetCore;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace AuthorizationServer.Controllers;

[ApiController]
[Route("[controller]")]
public class AuthorizationController(UserManager<IdentityUser> userManager) : Controller
{

    [HttpGet("~/connect/authorize")]
    public async Task<IActionResult> Authorize()
    {
        var request = HttpContext.GetOpenIddictServerRequest() ?? throw new InvalidOperationException("Invalid request");

        // если пользователь не залогинен → отправить на login
        if (User.Identity?.IsAuthenticated != true)
        {
            return Challenge(new AuthenticationProperties
            {
                RedirectUri = Request.Path + Request.QueryString
            });
        }

        var user = await userManager.GetUserAsync(User);

        var identity = new ClaimsIdentity(OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);

        identity.AddClaim(Claims.Subject, user?.Id!);

        identity.SetDestinations(claim =>
        {
            return claim.Type switch
            {
                Claims.Subject =>
                [
                    Destinations.AccessToken,
                    Destinations.IdentityToken
                ],

                Claims.Name => new[]
                {
                    Destinations.IdentityToken
                },

                _ =>
                [
                    Destinations.AccessToken
                ]
            };
        });

        var principal = new ClaimsPrincipal(identity);

        principal.SetScopes(request.GetScopes());
        
        principal.SetResources("resource_api");

        return SignIn(principal, OpenIddictServerAspNetCoreDefaults.AuthenticationScheme);
    }

}