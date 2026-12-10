using ECommerce.API.Data;
using ECommerce.API.DTOs;
using ECommerce.API.Models;
using ECommerce.API.Services;
using Microsoft.EntityFrameworkCore;
namespace ECommerce.API.Repositories;
public sealed class CatalogRepository(AppDbContext db):ICatalogRepository {
 public static IQueryable<Product> Filter(IQueryable<Product> source,CatalogQuery q){
  var p=source.Where(x=>x.IsActive&&x.Category.IsActive);
  if(!string.IsNullOrWhiteSpace(q.Keyword)){var term=q.Keyword.Trim().ToLower();p=p.Where(x=>x.Name.ToLower().Contains(term)||x.Description.ToLower().Contains(term)||x.Category.Name.ToLower().Contains(term));}
  if(q.CategoryId.HasValue)p=p.Where(x=>x.CategoryId==q.CategoryId.Value);
  if(q.MinPrice.HasValue)p=p.Where(x=>x.Price>=q.MinPrice.Value);
  if(q.MaxPrice.HasValue)p=p.Where(x=>x.Price<=q.MaxPrice.Value);
  return p;
 }
 public static IQueryable<Product> SortAndPage(IQueryable<Product> source,CatalogQuery q){
  var ordered=q.Sort switch {"priceAsc"=>source.OrderBy(x=>x.Price),"priceDesc"=>source.OrderByDescending(x=>x.Price),"nameDesc"=>source.OrderByDescending(x=>x.Name),_=>source.OrderBy(x=>x.Name)};
  return ordered.ThenBy(x=>x.Id).Skip((q.Page-1)*q.PageSize).Take(q.PageSize);
 }
 public async Task<CatalogPage> Search(CatalogQuery q){
  var filtered=Filter(db.Products.AsNoTracking(),q);var total=await filtered.CountAsync();
  var items=await SortAndPage(filtered,q).Select(p=>new ProductDto(p.Id,p.Name,p.Price,p.Stock,p.Category.Name,p.CategoryId,p.Description,p.IsActive)).ToListAsync();
  return new(items,total,q.Page,q.PageSize);
 }
}
