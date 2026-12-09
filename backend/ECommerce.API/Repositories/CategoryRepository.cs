using ECommerce.API.Data;
using ECommerce.API.Models;
using Microsoft.EntityFrameworkCore;
namespace ECommerce.API.Repositories;
public class CategoryRepository(AppDbContext db) : ICategoryRepository {
 public Task<List<Category>> All() => db.Categories.AsNoTracking().OrderBy(x=>x.Name).ToListAsync();
 public Task<Category?> Find(int id) => db.Categories.FirstOrDefaultAsync(x=>x.Id==id);
 public Task<bool> NameExists(string name,int exceptId) => db.Categories.AnyAsync(x=>x.Id!=exceptId && x.Name.ToUpper()==name.ToUpper());
 public Task<bool> HasProducts(int id) => db.Products.AnyAsync(x=>x.CategoryId==id);
 public async Task Add(Category item) { db.Categories.Add(item); await Save(); }
 public async Task Save() => await db.SaveChangesAsync();
 public async Task Remove(Category item) { db.Categories.Remove(item); await Save(); }
}
