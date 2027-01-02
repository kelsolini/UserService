using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.EntityFrameworkCore;
using UserService.Data;
using UserService.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var useSqlite = builder.Configuration.GetValue<bool>("UseSqlite");

builder.Services.AddDbContext<AuthDbContext>(o =>
{
    if (useSqlite)
        o.UseSqlite("Data Source=auth");
    else
        o.UseNpgsql(builder.Configuration.GetConnectionString("Default"));
});

// AUTH SERVICE
builder.Services.AddScoped<AuthService>();

builder.Services.AddScoped<RefreshTokenService>();

// JWT
builder.Services.AddSingleton<JwtService>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.MapInboundClaims = false; // ellers bytter .NET navn på "sub"
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            IssuerSigningKey = JwtService.LoadKey(builder.Configuration["Jwt:PublicKey"]!),
            ValidAlgorithms = [SecurityAlgorithms.RsaSha256],
            ValidateAudience = false
        };
    });

// CORS
builder.Services.AddCors(o => o.AddDefaultPolicy(p => p
    .WithOrigins(builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [])
    .WithMethods("GET", "POST", "PUT", "PATCH", "DELETE")
    .WithHeaders("Authorization", "Content-Type")));

var app = builder.Build();

if (useSqlite)
{
    using var scope = app.Services.CreateScope();
    scope.ServiceProvider.GetRequiredService<AuthDbContext>().Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseCors();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
