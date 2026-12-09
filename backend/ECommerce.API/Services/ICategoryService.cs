using ECommerce.API.DTOs;
namespace ECommerce.API.Services;
public interface ICategoryService { Task<List<CategoryDto>> All(); Task<CategoryDto> Get(int id); Task<CategoryDto> Create(CategoryRequest request); Task<CategoryDto> Update(int id,CategoryRequest request); Task Delete(int id); }
