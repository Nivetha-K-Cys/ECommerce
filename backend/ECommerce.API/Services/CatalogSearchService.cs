using ECommerce.API.DTOs;
using ECommerce.API.Repositories;
namespace ECommerce.API.Services;
public sealed class CatalogSearchService(ICatalogRepository repository){
 public Task<CatalogPage> Search(CatalogQuery q){
  if(q.Page<1||q.Page>100000||q.PageSize<1||q.PageSize>100||q.CategoryId is <=0||q.MinPrice is <0||q.MaxPrice is <0||(q.MinPrice.HasValue&&q.MaxPrice.HasValue&&q.MinPrice>q.MaxPrice)||q.Keyword?.Length>150||q.Sort is not ("nameAsc" or "nameDesc" or "priceAsc" or "priceDesc"))throw new CatalogException(400,"Invalid search, price, sort or page parameters.");
  return repository.Search(q);
 }
}
