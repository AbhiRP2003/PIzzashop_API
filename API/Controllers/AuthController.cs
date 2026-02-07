using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

public class AuthController : BaseController
{   
    [HttpGet("login")]
    public IActionResult Login() => Ok("Login successful");
}
