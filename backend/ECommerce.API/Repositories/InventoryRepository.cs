using ECommerce.API.Data;
using ECommerce.API.DTOs;
using ECommerce.API.Services;
using Microsoft.EntityFrameworkCore;
namespace ECommerce.API.Repositories;
public sealed class InventoryRepository(AppDbContext db):IInventoryRepository {
 static IQueryable<InventoryDto> Map(IQueryable<ECommerce.API.Models.Inventory> q)=>q.Select(i=>new InventoryDto(i.InventoryId,i.ProductId,i.Product.Name,i.AvailableStock,i.ReorderLevel,i.LastUpdated,i.Product.IsActive));
 public Task<List<InventoryDto>> GetAll(string status){var q=db.Inventory.AsNoTracking();q=status switch{"low"=>q.Where(i=>i.AvailableStock>0&&i.AvailableStock<=i.ReorderLevel),"out"=>q.Where(i=>i.AvailableStock==0),_=>q};return Map(q.OrderBy(i=>i.Product.Name).ThenBy(i=>i.ProductId)).ToListAsync();}
 public Task<InventoryDto?> Get(int id)=>Map(db.Inventory.AsNoTracking().Where(i=>i.ProductId==id)).SingleOrDefaultAsync();
 public async Task<InventoryDto> Adjust(int id,int quantity){
  // Atomic conditional update: Products is the source of truth, SQL trigger mirrors stock in the same transaction.
  var changed=await db.Products.Where(p=>p.Id==id&&(long)p.Stock+quantity>=0&&(long)p.Stock+quantity<=int.MaxValue).ExecuteUpdateAsync(s=>s.SetProperty(p=>p.Stock,p=>p.Stock+quantity));
  if(changed==0){if(!await db.Products.AnyAsync(p=>p.Id==id))throw new CatalogException(404,"Product not found.");throw new CatalogException(409,"Adjustment would exceed available stock or stock limit.");}
  return await Get(id)??throw new InvalidOperationException("Inventory synchronization missing.");
 }
}
