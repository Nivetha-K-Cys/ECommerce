using ECommerce.API.DTOs;
namespace ECommerce.API.Repositories;
public interface IInventoryRepository {
 Task<List<InventoryDto>> GetAll(string status);
 Task<InventoryDto?> Get(int id);
 Task<InventoryDto> Adjust(int id,int quantity);
}
