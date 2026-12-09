using ECommerce.API.DTOs;
using ECommerce.API.Models;
using ECommerce.API.Repositories;
using Microsoft.EntityFrameworkCore;
namespace ECommerce.API.Services;
public class CategoryService(ICategoryRepository repo) : ICategoryService {
 static CategoryDto Map(Category x) => new(x.Id,x.Name,x.Description,x.IsActive);
 async Task<Category> Find(int id) => await repo.Find(id) ?? throw new CatalogException(404,"Category not found.");
 async Task Validate(CategoryRequest r,int id) {
  if(string.IsNullOrWhiteSpace(r.Name)||r.Name.Trim().Length>100||r.Description is null||r.Description.Length>500) throw new CatalogException(400,"Invalid category data.");
  if(await repo.NameExists(r.Name.Trim(),id)) throw new CatalogException(409,"Category name already exists.");
 }
 static void Apply(Category x,CategoryRequest r) { x.Name=r.Name.Trim(); x.Description=r.Description.Trim(); x.IsActive=r.IsActive; }
 public async Task<List<CategoryDto>> All() => (await repo.All()).Select(Map).ToList();
 public async Task<CategoryDto> Get(int id) => Map(await Find(id));
 public async Task<CategoryDto> Create(CategoryRequest r) { await Validate(r,0); var x=new Category(); Apply(x,r); await Persist(()=>repo.Add(x)); return Map(x); }
 public async Task<CategoryDto> Update(int id,CategoryRequest r) { var x=await Find(id); await Validate(r,id); Apply(x,r); await Persist(repo.Save); return Map(x); }
 public async Task Delete(int id) { var x=await Find(id); if(await repo.HasProducts(id)) throw new CatalogException(409,"Category contains products. Move or delete them first."); await Persist(()=>repo.Remove(x)); }
 static async Task Persist(Func<Task> action) { try { await action(); } catch(DbUpdateException e) when(e.InnerException is Microsoft.Data.SqlClient.SqlException sql && sql.Number is 2601 or 2627 or 547) { throw new CatalogException(409,"Category conflicts with existing data."); } }
}
