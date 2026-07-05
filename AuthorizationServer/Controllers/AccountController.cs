using AuthorizationServer.Dtos;
using AuthorizationServer.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthorizationServer.Controllers;

[ApiController]
[Route("[controller]")]
public class AccountController(IAuthenticationService authService) : Controller
{

    [HttpGet("login")]
    public IActionResult Login(string? returnUrl)
    {
        return View(new LoginRequestDto("", "", returnUrl));
    }

    [Authorize]
    [HttpGet("profile")]
    public IActionResult Profile() => View();

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromForm] LoginRequestDto request)
    {
        var success = await authService.LoginAsync(request);

        if (!success)
        {
            ModelState.AddModelError("", "Неверный логин или пароль.");
            return View(request);
        }

        if (!string.IsNullOrEmpty(request.ReturnUrl))
            return LocalRedirect(request.ReturnUrl);

        return RedirectToAction(nameof(Profile));
    }

}