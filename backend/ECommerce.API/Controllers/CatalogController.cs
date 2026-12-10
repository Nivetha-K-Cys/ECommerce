using ECommerce.API.DTOs;
using ECommerce.API.Services;
using Microsoft.AspNetCore.Mvc;
namespace ECommerce.API.Controllers;
[ApiController,Route("api/products/search")]
public sealed class CatalogController(CatalogSearchService service):ControllerBase {
 [HttpGet] public async Task<IActionResult> Search([FromQuery] CatalogQuery query)=>Ok(await service.Search(query));
}
