using System.ComponentModel.DataAnnotations;

namespace UserService.Dtos;

public record RegisterRequest(
    [Required, EmailAddress, MaxLength(255)] string Email,
    [Required, StringLength(72, MinimumLength = 8)] string Password,
    [Required] string Name);

public record LoginRequest(
    [Required, EmailAddress] string Email,
    [Required] string Password);

public record UserResponse(long Id, string Email, string Name);
public record AuthResponse(
    string AccessToken, string RefreshToken, string TokenType, int ExpiresInSeconds);

public record RefreshRequest([Required] string RefreshToken);

public record ProfileResponse(long Id, string Email, string Name, string? ProfilePictureUrl);

public record UpdateProfileRequest(
    [MinLength(1), MaxLength(255), RegularExpression(@".*\S.*", ErrorMessage = "must not be blank")] string? Name,
    [MaxLength(500)] string? ProfilePictureUrl);