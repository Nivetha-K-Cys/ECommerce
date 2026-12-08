using ECommerce.API.Data;
using Microsoft.AspNetCore.Mvc;
namespace ECommerce.API.Controllers;
[ApiController]
[Route("api/health")]
public class HealthController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var connected = await db.Database.CanConnectAsync();
        var response = new { api = "Running", database = connected ? "Connected" : "Disconnected" };
        return connected ? Ok(response) : StatusCode(503, response);
    }
}
