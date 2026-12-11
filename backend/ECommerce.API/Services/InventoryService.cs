using ECommerce.API.DTOs;
using ECommerce.API.Repositories;
namespace ECommerce.API.Services;
public sealed class InventoryService(IInventoryRepository repo){
 public Task<List<InventoryDto>> GetAll(string status="all") {if(status is not ("all" or "low" or "out"))throw new CatalogException(400,"Invalid inventory filter.");return repo.GetAll(status);}
 public Task<InventoryDto> Adjust(int id,StockAdjustment input){if(id<=0||input.Quantity==0)throw new CatalogException(400,"Enter a nonzero stock adjustment.");return repo.Adjust(id,input.Quantity);}
}
