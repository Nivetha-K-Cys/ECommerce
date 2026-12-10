using ECommerce.API.DTOs;
namespace ECommerce.API.Repositories;
public interface ICatalogRepository { Task<CatalogPage> Search(CatalogQuery query); }
