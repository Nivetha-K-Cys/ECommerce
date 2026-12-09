using ECommerce.API.Models;
namespace ECommerce.API.Services;
public interface IProductRepository {
 Task<List<ProductDto>> GetAllAsync(); Task<Product?> Find(int id); Task<bool> HasOrders(int id); Task Add(Product item); Task Save(); Task Remove(Product item);
}
