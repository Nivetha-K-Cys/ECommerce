using ECommerce.API.DTOs;
using ECommerce.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace ECommerce.API.Controllers;
[ApiController,Authorize(Roles="Customer"),Route("api/cart")]
public sealed class CartController(CartService service):ControllerBase {
 int UserId=>int.Parse(User.FindFirst("sub")!.Value);
 [HttpGet] public async Task<IActionResult> Get()=>Ok(await service.Get(UserId));
 [HttpPost("items")] public async Task<IActionResult> Add(AddCartRequest r)=>Ok(await service.Add(UserId,r));
 [HttpPut("items/{productId:int}")] public async Task<IActionResult> Update(int productId,QuantityRequest r)=>Ok(await service.Update(UserId,productId,r));
 [HttpDelete("items/{productId:int}")] public async Task<IActionResult> Remove(int productId)=>Ok(await service.Remove(UserId,productId));
}
