using ECommerce.API.DTOs;
using ECommerce.API.Repositories;
using ECommerce.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace ECommerce.API.Controllers;
[ApiController,Route("api/auth")]
public sealed class AuthController(AuthService auth,IUserRepository users):ControllerBase {
 [AllowAnonymous,HttpPost("register")] public async Task<IActionResult> Register(RegisterRequest request)=>StatusCode(201,await auth.Register(request));
 [AllowAnonymous,HttpPost("login")] public async Task<IActionResult> Login(LoginRequest request)=>Ok(await auth.Login(request));
 [Authorize,HttpGet("me")] public async Task<IActionResult> Me() {
  if(!int.TryParse(User.FindFirst("sub")?.Value,out var id)) return Unauthorized();
  var u=await users.FindById(id); return u is {IsActive:true}?Ok(AuthService.ToDto(u)):Unauthorized();
 }
 [Authorize(Roles="Admin"),HttpGet("admin")] public IActionResult Admin()=>Ok(new {message="Admin access granted"});
 [Authorize(Roles="Customer"),HttpGet("customer")] public IActionResult Customer()=>Ok(new {message="Customer access granted"});
}
