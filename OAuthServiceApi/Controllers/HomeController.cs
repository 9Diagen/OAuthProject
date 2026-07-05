using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OAuthServiceApi.Services;

namespace OAuthServiceApi.Controllers;

[ApiController]
[Route("[controller]")]
public class HomeController(IResourceApiService resourceApi) : Controller
{
    
    [Authorize]
    [HttpGet("secure")]
    public async Task<IActionResult> Secure()
    {
        var accessToken =
            await HttpContext.GetTokenAsync("access_token");

        var data = await resourceApi.GetSecureData(accessToken!);

        var idToken = await HttpContext.GetTokenAsync("id_token");

        return Ok($"You are on secure page. SecureData: {data}\nId token: {idToken}");
    }

}
