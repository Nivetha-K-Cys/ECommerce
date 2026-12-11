using ECommerce.API.DTOs;
using ECommerce.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace ECommerce.API.Controllers;
[ApiController,Route("api/admin/inventory"),Authorize(Roles="Admin")]
public sealed class InventoryController(InventoryService service):ControllerBase{
 [HttpGet] public async Task<IActionResult> Get([FromQuery]string status="all")=>Ok(await service.GetAll(status));
 [HttpGet("low-stock")] public async Task<IActionResult> Low()=>Ok(await service.GetAll("low"));
 [HttpGet("out-of-stock")] public async Task<IActionResult> Out()=>Ok(await service.GetAll("out"));
 [HttpPost("{id:int}/adjust")] public async Task<IActionResult> Adjust(int id,StockAdjustment input)=>Ok(await service.Adjust(id,input));
}
