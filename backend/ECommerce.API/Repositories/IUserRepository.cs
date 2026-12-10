using ECommerce.API.Models;
namespace ECommerce.API.Repositories;
public interface IUserRepository {
 Task<AppUser?> FindByEmail(string email);
 Task<AppUser?> FindById(int id);
 Task Add(AppUser user);
 Task Save();
}
