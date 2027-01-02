using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using UserService.Dtos;
using UserService.Services;

namespace UserService.Controllers;

[ApiController]
[Route("auth")]
public class AuthController(AuthService auth) : ControllerBase
{
    [HttpPost("register")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> Register(RegisterRequest req) =>
    StatusCode(201, await auth.RegisterAsync(req));

    [HttpPost("login")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> Login(LoginRequest req) =>
        Ok(await auth.LoginAsync(req));

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(RefreshRequest req) =>
        Ok(await auth.RefreshAsync(req));

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(RefreshRequest req)
    {
        await auth.LogoutAsync(req);
        return NoContent();
    }
}