using Microsoft.EntityFrameworkCore;
using UserService.Dtos;
using UserService.Models;
using UserService.Data;

namespace UserService.Services;

public class AuthService(AuthDbContext db, JwtService jwt, RefreshTokenService refreshTokens)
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

        return await IssueAsync(user);
    }

    /* Bytter et refresh token inn i nye tokens */
    public async Task<AuthResponse?> RefreshAsync(RefreshRequest req)
    {
        var userId = await refreshTokens.ConsumeAsync(req.RefreshToken);
        if (userId is null) return null;

        var user = await db.Users.FindAsync(userId.Value);
        return user is null ? null : await IssueAsync(user);
    }

    /* Logger ut ved å sperre refresh tokenet */
    public Task LogoutAsync(RefreshRequest req) => refreshTokens.RevokeAsync(req.RefreshToken);

    /* Lager begge tokens, brukes av både login og refresh */
    private async Task<AuthResponse> IssueAsync(User user) => new(
        jwt.CreateToken(user),
        await refreshTokens.CreateAsync(user.Id),
        "Bearer",
        jwt.ExpiresInSeconds);

    private static string Normalize(string email) => email.Trim().ToLowerInvariant();
}
