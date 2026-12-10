using ECommerce.API.Data;
using ECommerce.API.Models;
using Microsoft.EntityFrameworkCore;
namespace ECommerce.API.Repositories;
public sealed class UserRepository(AppDbContext db) : IUserRepository {
 public Task<AppUser?> FindByEmail(string email) => db.Users.SingleOrDefaultAsync(x=>x.Email==email);
 public Task<AppUser?> FindById(int id) => db.Users.SingleOrDefaultAsync(x=>x.UserId==id);
 public async Task Add(AppUser user) { db.Users.Add(user); await db.SaveChangesAsync(); }
 public async Task Save() => await db.SaveChangesAsync();
}
