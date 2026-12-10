using System.ComponentModel.DataAnnotations;
namespace ECommerce.API.DTOs;
public sealed record RegisterRequest([Required, StringLength(150, MinimumLength=2)] string Name,
 [Required, EmailAddress, StringLength(254)] string Email,
 [Required, StringLength(128, MinimumLength=12)] string Password);
public sealed record LoginRequest([Required, EmailAddress, StringLength(254)] string Email,
 [Required, StringLength(128)] string Password);
public sealed record UserDto(int UserId, string Name, string Email, string Role);
public sealed record AuthResponse(string Token, UserDto User);
