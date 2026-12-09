using ECommerce.API.DTOs;
namespace ECommerce.API.Services;
public interface IProductService { Task<List<ProductDto>> GetAllAsync(); Task<ProductDto> Get(int id); Task<ProductDto> Create(ProductRequest request); Task<ProductDto> Update(int id,ProductRequest request); Task Delete(int id); }
