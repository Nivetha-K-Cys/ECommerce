using ECommerce.API.DTOs;
using ECommerce.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace ECommerce.API.Controllers;
[ApiController,Route("api/orders"),Authorize(Roles="Customer")]
public sealed class OrdersController(OrderService service):ControllerBase {
 int UserId=>int.Parse(User.FindFirst("sub")!.Value);
 [HttpPost("checkout")] public async Task<IActionResult> Checkout(CheckoutRequest r){var result=await service.Checkout(UserId,r);return CreatedAtAction(nameof(Details),new{id=result.OrderId},result);}
 [HttpGet] public async Task<IActionResult> History()=>Ok(await service.History(UserId));
 [HttpGet("{id:int}")] public async Task<IActionResult> Details(int id)=>Ok(await service.Details(UserId,id));
 [HttpPost("{id:int}/cancel")] public async Task<IActionResult> Cancel(int id)=>Ok(await service.Cancel(UserId,id));
}
[ApiController,Route("api/admin/orders"),Authorize(Roles="Admin")]
public sealed class AdminOrdersController(OrderService service):ControllerBase {
 [HttpGet] public async Task<IActionResult> History()=>Ok(await service.AdminHistory());
 [HttpPut("{id:int}/status")] public async Task<IActionResult> Status(int id,OrderStatusRequest r)=>Ok(await service.Advance(id,r.Status));
}
