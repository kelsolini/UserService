using Microsoft.AspNetCore.Mvc;
using UserService.Dtos;
using UserService.Services;

namespace UserService.Controllers;

[ApiController]
[Route("auth")]
public class AuthController(AuthService auth) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest req)
    {
        var user = await auth.RegisterAsync(req);
        return user is null
            ? Conflict(new { message = "Email already registered" })
            : StatusCode(201, user);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest req)
    {
        var user = await auth.LoginAsync(req);
        return user is null
            ? Unauthorized(new { message = "Invalid credentials" })
            : Ok(user);
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(RefreshRequest req)
    {
        var tokens = await auth.RefreshAsync(req);
        return tokens is null
            ? Unauthorized(new { message = "Invalid refresh token" })
            : Ok(tokens);
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(RefreshRequest req)
    {
        await auth.LogoutAsync(req);
        return NoContent();
    }
}