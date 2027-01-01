using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using UserService.Models;

namespace UserService.Services;

public class JwtService(IConfiguration config)
{
    // Den private nøkkelen, som signerer tokenene
    private readonly RsaSecurityKey _key = LoadKey(config["Jwt:PrivateKey"]!);
    private readonly int _minutes = config.GetValue<int>("Jwt:AccessMinutes");

    public int ExpiresInSeconds => _minutes * 60;

    // Lager et token for en bruker
    public string CreateToken(User user)
    {
        var now = DateTime.UtcNow;
        return new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = config["Jwt:Issuer"],
            IssuedAt = now,
            Expires = now.AddMinutes(_minutes),
            Claims = new Dictionary<string, object>
            {
                ["sub"] = user.Id.ToString(),
                ["email"] = user.Email
            },
            SigningCredentials = new SigningCredentials(_key, SecurityAlgorithms.RsaSha256)
        });
    }

    // Gjør teksten fra user-secrets om til en nøkkel
    public static RsaSecurityKey LoadKey(string base64Pem)
    {
        var rsa = RSA.Create();
        rsa.ImportFromPem(Encoding.UTF8.GetString(Convert.FromBase64String(base64Pem)));
        return new RsaSecurityKey(rsa);
    }
}