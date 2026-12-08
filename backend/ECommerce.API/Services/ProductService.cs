using ECommerce.API.Data;
using Microsoft.EntityFrameworkCore;
namespace ECommerce.API.Services;
public record ProductDto(int Id, string Name, decimal Price, int Stock, string Category);
public interface IProductRepository { Task<List<ProductDto>> GetAllAsync(); }
public class ProductRepository(AppDbContext db) : IProductRepository
{
    public Task<List<ProductDto>> GetAllAsync() => db.Products.AsNoTracking().OrderBy(p => p.Id)
        .Select(p => new ProductDto(p.Id, p.Name, p.Price, p.Stock, p.Category.Name)).ToListAsync();
}
public interface IProductService { Task<List<ProductDto>> GetAllAsync(); }
public class ProductService(IProductRepository repository) : IProductService
{
    public Task<List<ProductDto>> GetAllAsync() => repository.GetAllAsync();
}
