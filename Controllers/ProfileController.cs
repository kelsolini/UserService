using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserService.Data;
using UserService.Dtos;

namespace UserService.Controllers;

[ApiController]
[Authorize] // krever gyldig token
[Route("profile")]
public class ProfileController(AuthDbContext db) : ControllerBase
{
    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        // Bruker-ID-en hentes fra tokenet
        var userId = long.Parse(User.FindFirstValue("sub")!);
        var user = await db.Users.FindAsync(userId);
        return user is null
            ? NotFound()
            : Ok(new UserResponse(user.Id, user.Email, user.Name));
    }
}