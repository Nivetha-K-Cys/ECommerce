using ECommerce.API.DTOs;
using ECommerce.API.Services;
using Microsoft.AspNetCore.Mvc;
namespace ECommerce.API.Controllers;
[ApiController, Route("api/products")]
public class ProductsController(IProductService service) : ControllerBase {
 [HttpGet] public async Task<IActionResult> All() => Ok(await service.GetAllAsync());
 [HttpGet("{id:int}")] public async Task<IActionResult> Get(int id) => Ok(await service.Get(id));
 [HttpPost] public async Task<IActionResult> Create(ProductRequest request) { var item=await service.Create(request); return CreatedAtAction(nameof(Get),new {id=item.Id},item); }
 [HttpPut("{id:int}")] public async Task<IActionResult> Update(int id,ProductRequest request) => Ok(await service.Update(id,request));
 [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) { await service.Delete(id); return NoContent(); }
}
