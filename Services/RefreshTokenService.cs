using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using UserService.Data;
using UserService.Models;

namespace UserService.Services;

public class RefreshTokenService(AuthDbContext db, IConfiguration config)
{
    private const int GraceSeconds = 10;

    // Lager et nytt token og lagrer bare hashen
    public async Task<string> CreateAsync(long userId)
    {
        var raw = Base64UrlEncoder.Encode(RandomNumberGenerator.GetBytes(32));

        db.RefreshTokens.Add(new RefreshToken
        {
            UserId = userId,
            TokenHash = Hash(raw),
            ExpiresAt = DateTime.UtcNow.AddDays(config.GetValue<int>("Jwt:RefreshDays"))
        });
        await db.SaveChangesAsync();
        return raw;
    }

    // Bruker opp tokenet. Gir bruker-ID hvis det er gyldig, ellers null
    public async Task<long?> ConsumeAsync(string raw)
    {
        var hash = Hash(raw);
        var now = DateTime.UtcNow;
        var token = await db.RefreshTokens.AsNoTracking()
            .SingleOrDefaultAsync(t => t.TokenHash == hash);

        if (token is null) return null;

        if (token.Revoked)
        {
            // Brukt før: kan være stjålet, så alle tokenene sperres
            var justRotated = token.RevokedAt is { } at && at.AddSeconds(GraceSeconds) > now;
            if (!justRotated)
                await db.RefreshTokens
                    .Where(t => t.UserId == token.UserId && !t.Revoked)
                    .ExecuteUpdateAsync(s => s.SetProperty(t => t.Revoked, true));
            return null;
        }

        if (token.ExpiresAt < now) return null;

        // Kommer to requests samtidig, vinner bare én
        var changed = await db.RefreshTokens
            .Where(t => t.Id == token.Id && !t.Revoked)
            .ExecuteUpdateAsync(s => s
                .SetProperty(t => t.Revoked, true)
                .SetProperty(t => t.RevokedAt, (DateTime?)now));

        return changed == 1 ? token.UserId : null;
    }

    // Utlogging
    public async Task RevokeAsync(string raw)
    {
        var hash = Hash(raw);
        await db.RefreshTokens
            .Where(t => t.TokenHash == hash)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.Revoked, true));
    }

    private static string Hash(string raw) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(raw))).ToLowerInvariant();
}