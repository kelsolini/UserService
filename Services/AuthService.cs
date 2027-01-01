using Microsoft.EntityFrameworkCore;
using UserService.Dtos;
using UserService.Models;
using UserService.Data;

namespace UserService.Services;

public class AuthService(AuthDbContext db, JwtService jwt)
{
    public async Task<UserResponse?> RegisterAsync(RegisterRequest req)
    {
        /* Sjekker om mailen er i bruk, hvis ja, returner null */
        var email = Normalize(req.Email);
        if (await db.Users.AnyAsync(u => u.Email == email))
            return null;

        /* Hvis ikke, oprett ny bruker */
        var user = new User
        {
            Email = email,
            Name = req.Name.Trim(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password)
        };

        /* Legg til ny bruker i database */
        db.Users.Add(user);
        await db.SaveChangesAsync();
        return new UserResponse(user.Id, user.Email, user.Name);
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest req)
    {
        var email = Normalize(req.Email);
        var user = await db.Users.SingleOrDefaultAsync(u => u.Email == email);

        if (user?.PasswordHash is null ||
            !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
            return null;

        return new AuthResponse(jwt.CreateToken(user), "Bearer", jwt.ExpiresInSeconds);
    }

    private static string Normalize(string email) => email.Trim().ToLowerInvariant();
}
