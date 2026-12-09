using ECommerce.API.DTOs;
using ECommerce.API.Models;
using ECommerce.API.Repositories;
using Microsoft.EntityFrameworkCore;
namespace ECommerce.API.Services;
public class ProductService(IProductRepository repository, ICategoryRepository? categories = null) : IProductService {
 public Task<List<ProductDto>> GetAllAsync() => repository.GetAllAsync();
 static ProductDto Map(Product x) => new(x.Id,x.Name,x.Price,x.Stock,x.Category.Name,x.CategoryId,x.Description,x.IsActive);
 async Task<Product> Find(int id) => await repository.Find(id) ?? throw new CatalogException(404,"Product not found.");
 async Task<Category> Validate(ProductRequest r) {
  if(string.IsNullOrWhiteSpace(r.Name)||r.Name.Trim().Length>150||r.Description is null||r.Description.Length>500||r.Price<0||r.Price>9999999999999999.99m||decimal.Round(r.Price,2)!=r.Price||r.Stock<0||r.CategoryId<=0) throw new CatalogException(400,"Invalid product data (price must be nonnegative, maximum two decimals).");
  return await (categories ?? throw new InvalidOperationException("Category repository required.")).Find(r.CategoryId) ?? throw new CatalogException(400,"Category does not exist.");
 }
 static void Apply(Product x,ProductRequest r,Category c) { x.Name=r.Name.Trim(); x.Description=r.Description.Trim(); x.Price=r.Price; x.Stock=r.Stock; x.CategoryId=c.Id; x.Category=c; x.IsActive=r.IsActive; }
 public async Task<ProductDto> Get(int id) => Map(await Find(id));
 public async Task<ProductDto> Create(ProductRequest r) { var c=await Validate(r); var x=new Product(); Apply(x,r,c); await Persist(()=>repository.Add(x)); return Map(x); }
 public async Task<ProductDto> Update(int id,ProductRequest r) { var x=await Find(id); var c=await Validate(r); Apply(x,r,c); await Persist(repository.Save); return Map(x); }
 public async Task Delete(int id) { var x=await Find(id); if(await repository.HasOrders(id)) throw new CatalogException(409,"Product is referenced by an order."); await Persist(()=>repository.Remove(x)); }
 static async Task Persist(Func<Task> action) { try { await action(); } catch(DbUpdateException e) when(e.InnerException is Microsoft.Data.SqlClient.SqlException sql && sql.Number is 2601 or 2627 or 547) { throw new CatalogException(409,"Product conflicts with existing data."); } }
}
