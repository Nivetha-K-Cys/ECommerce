using ECommerce.API.Data;
using ECommerce.API.Models;
using Microsoft.EntityFrameworkCore;
namespace ECommerce.API.Services;
public class ProductRepository(AppDbContext db) : IProductRepository {
 public Task<List<ProductDto>> GetAllAsync() => db.Products.AsNoTracking().OrderBy(p=>p.Id).Select(p=>new ProductDto(p.Id,p.Name,p.Price,p.Stock,p.Category.Name,p.CategoryId,p.Description,p.IsActive)).ToListAsync();
 public Task<Product?> Find(int id) => db.Products.Include(x=>x.Category).FirstOrDefaultAsync(x=>x.Id==id);
 public Task<bool> HasOrders(int id) => db.OrderItems.AnyAsync(x=>x.ProductId==id);
 public async Task Add(Product item) { db.Products.Add(item); await Save(); }
 public async Task Save() => await db.SaveChangesAsync();
 public async Task Remove(Product item) { db.Products.Remove(item); await Save(); }
}
