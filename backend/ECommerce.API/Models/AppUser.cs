namespace ECommerce.API.Models;
public sealed class AppUser {
 public int UserId { get; set; }
 public string Name { get; set; } = "";
 public string Email { get; set; } = "";
 public string PasswordHash { get; set; } = "";
 public string Role { get; set; } = "Customer";
 public bool IsActive { get; set; } = true;
}
