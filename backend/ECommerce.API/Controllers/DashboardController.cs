using ECommerce.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace ECommerce.API.Controllers;
[ApiController,Route("api/admin/dashboard"),Authorize(Roles="Admin")]
public sealed class DashboardController(DashboardService service):ControllerBase{
 [HttpGet("summary")] public async Task<IActionResult> Summary()=>Ok(await service.Summary());
}
