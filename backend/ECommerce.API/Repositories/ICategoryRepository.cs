using ECommerce.API.Models;
namespace ECommerce.API.Repositories;
public interface ICategoryRepository {
 Task<List<Category>> All(); Task<Category?> Find(int id); Task<bool> NameExists(string name, int exceptId); Task<bool> HasProducts(int id); Task Add(Category item); Task Save(); Task Remove(Category item);
}
