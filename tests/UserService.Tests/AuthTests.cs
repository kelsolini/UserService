using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.IdentityModel.Tokens;
using UserService.Dtos;
using Xunit;

namespace UserService.Tests;

public class AuthTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Samme_epost_to_ganger_gir_409()
    {
        var req = new RegisterRequest(NyEpost(), "passord123", "Test");

        var first = await _client.PostAsJsonAsync("/auth/register", req);
        var second = await _client.PostAsJsonAsync("/auth/register", req);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }

    [Fact]
    public async Task Feil_passord_gir_401()
    {
        var email = NyEpost();
        await _client.PostAsJsonAsync("/auth/register", new RegisterRequest(email, "passord123", "Test"));

        var res = await _client.PostAsJsonAsync("/auth/login", new LoginRequest(email, "feilpassord"));

        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
    }

    [Fact]
    public async Task Profil_krever_gyldig_token()
    {
        var tokens = await LoggInnNyBruker();

        Assert.Equal(HttpStatusCode.Unauthorized, await HentProfil(null));
        Assert.Equal(HttpStatusCode.OK, await HentProfil(tokens.AccessToken));
    }

    [Fact]
    public async Task Endret_token_blir_avvist()
    {
        var tokens = await LoggInnNyBruker();

        // Prøver å bli en annen bruker ved å endre "sub"
        var parts = tokens.AccessToken.Split('.');
        var payload = Base64UrlEncoder.Decode(parts[1]).Replace("\"sub\":\"", "\"sub\":\"9");
        parts[1] = Base64UrlEncoder.Encode(payload);

        Assert.Equal(HttpStatusCode.Unauthorized, await HentProfil(string.Join('.', parts)));
    }

    [Fact]
    public async Task Refresh_token_virker_bare_en_gang()
    {
        var req = new RefreshRequest((await LoggInnNyBruker()).RefreshToken);

        var first = await _client.PostAsJsonAsync("/auth/refresh", req);
        var second = await _client.PostAsJsonAsync("/auth/refresh", req);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, second.StatusCode);
    }

    [Fact]
    public async Task Utlogging_sperrer_refresh_token()
    {
        var req = new RefreshRequest((await LoggInnNyBruker()).RefreshToken);

        var logout = await _client.PostAsJsonAsync("/auth/logout", req);
        var refresh = await _client.PostAsJsonAsync("/auth/refresh", req);

        Assert.Equal(HttpStatusCode.NoContent, logout.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, refresh.StatusCode);
    }

    // Hjelpemetoder
    private static string NyEpost() => $"{Guid.NewGuid()}@test.no";

    private async Task<AuthResponse> LoggInnNyBruker()
    {
        var email = NyEpost();
        await _client.PostAsJsonAsync("/auth/register", new RegisterRequest(email, "passord123", "Test"));
        var res = await _client.PostAsJsonAsync("/auth/login", new LoginRequest(email, "passord123"));
        return (await res.Content.ReadFromJsonAsync<AuthResponse>())!;
    }

    private async Task<HttpStatusCode> HentProfil(string? token)
    {
        var req = new HttpRequestMessage(HttpMethod.Get, "/profile/me");
        if (token is not null)
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return (await _client.SendAsync(req)).StatusCode;
    }
}