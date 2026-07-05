using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ResourceApi.Controllers;

[ApiController]
[Route("[controller]")]
public class ApiController : Controller
{

    [HttpGet("get-secure-data")]
    [Authorize]
    public IActionResult GetSecureData()
    {
        return Ok(new { Value = "SecureData" });
    }
    
}