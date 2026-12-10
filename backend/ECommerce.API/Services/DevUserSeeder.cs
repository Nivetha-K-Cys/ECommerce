using ECommerce.API.Models;
using ECommerce.API.Repositories;
using Microsoft.AspNetCore.Identity;
namespace ECommerce.API.Services;
public static class DevUserSeeder {
 public static async Task Run(IServiceProvider services) {
  using var scope=services.CreateScope();
  var users=scope.ServiceProvider.GetRequiredService<IUserRepository>();
  var hasher=scope.ServiceProvider.GetRequiredService<IPasswordHasher<AppUser>>();
  foreach(var (email,role,variable) in new[]{("admin@example.test","Admin","DAY3_ADMIN_PASSWORD"),("customer@example.test","Customer","DAY3_CUSTOMER_PASSWORD")}) {
   var existing=await users.FindByEmail(email);
   if(existing!=null) { if(existing.Role!=role) throw new InvalidOperationException("Sample email has unexpected role: "+email); Console.WriteLine("Existing sample user preserved: "+email); continue; }
   var pass=Environment.GetEnvironmentVariable(variable);
   if(string.IsNullOrWhiteSpace(pass)||pass.Length<12||pass.Length>128) throw new InvalidOperationException("Sample password must be 12-128 characters.");
   var u=new AppUser{Name=role+" Demo",Email=email,Role=role,IsActive=true}; u.PasswordHash=hasher.HashPassword(u,pass); await users.Add(u);
   Console.WriteLine("Created sample "+role+": "+email);
  }
 }
}
