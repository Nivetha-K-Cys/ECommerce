using ECommerce.API.Models;
namespace ECommerce.API.Repositories;
public interface ICartRepository {
 Task<Cart?> Get(int userId);
 Task<Cart> Change(int userId,int productId,bool create,Action<Cart,Product?> action);
}
