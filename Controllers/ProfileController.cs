using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserService.Data;
using UserService.Dtos;
using UserService.Exceptions;
using UserService.Models;

namespace UserService.Controllers;

[ApiController]
[Authorize] // krever gyldig token
[Route("profile")]
public class ProfileController(AuthDbContext db) : ControllerBase
{
    [HttpGet("me")]
    public async Task<IActionResult> Me() => Ok(ToResponse(await FindUserAsync()));

    [HttpPatch("me")]
    public async Task<IActionResult> Update(UpdateProfileRequest req)
    {
        var user = await FindUserAsync();

        // null betyr "ikke sendt", så da lar vi feltet være
        if (req.Name is not null)
            user.Name = req.Name.Trim();
        if (req.ProfilePictureUrl is not null)
            user.ProfilePictureUrl = string.IsNullOrWhiteSpace(req.ProfilePictureUrl)
                ? null
                : req.ProfilePictureUrl.Trim();

        await db.SaveChangesAsync();
        return Ok(ToResponse(user));
    }

    private async Task<User> FindUserAsync()
    {
        var userId = long.Parse(User.FindFirstValue("sub")!);
        return await db.Users.FindAsync(userId) ?? throw new ApiException(404, "User not found");
    }

    private static ProfileResponse ToResponse(User user) =>
        new(user.Id, user.Email, user.Name, user.ProfilePictureUrl);
}