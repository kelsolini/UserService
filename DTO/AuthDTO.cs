using System.ComponentModel.DataAnnotations;

namespace UserService.DTO;

public record RegisterRequest(
    [Required, EmailAddress, MaxLength(255)] string Email,
    [Required, StringLength(72, MinimumLength = 8)] string Password,
    [Required] string Name);

public record LoginRequest(
    [Required, EmailAddress] string Email,
    [Required] string Password);

public record LoginRequest(
    [Required, EmailAddress] string Email,
    [Required] string Password);