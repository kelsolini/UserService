using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using UserService.Data;

namespace UserService.Tests;

// Starter API-et med egen database og egne nøkler
public class ApiFactory : WebApplicationFactory<Program>
{
    private const string Db =
        "Host=localhost;Port=5433;Database=auth_test;Username=postgres;Password=devpassord";

    public ApiFactory()
    {
        // Start med tom database hver gang
        var options = new DbContextOptionsBuilder<AuthDbContext>().UseNpgsql(Db).Options;
        using var db = new AuthDbContext(options);
        db.Database.EnsureDeleted();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        using var rsa = RSA.Create(2048);
        builder.UseSetting("ConnectionStrings:Default", Db);
        builder.UseSetting("Jwt:PrivateKey", ToBase64(rsa.ExportPkcs8PrivateKeyPem()));
        builder.UseSetting("Jwt:PublicKey", ToBase64(rsa.ExportSubjectPublicKeyInfoPem()));
        builder.UseSetting("RateLimit:PermitLimit", "1000");
    }

    private static string ToBase64(string pem) => Convert.ToBase64String(Encoding.UTF8.GetBytes(pem));
}