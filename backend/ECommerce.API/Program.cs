using ECommerce.API.Models;
using ECommerce.API.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using ECommerce.API.Data;
using ECommerce.API.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args.Where(a=>a!="--seed-day3").ToArray());
builder.Services.AddSingleton(sp => new JwtTokenService(sp.GetRequiredService<IConfiguration>()["Jwt:Key"] ?? throw new InvalidOperationException("Configure Jwt:Key using user-secrets.")));
builder.Services.AddScoped<IUserRepository,UserRepository>();
builder.Services.AddScoped<IPasswordHasher<AppUser>,PasswordHasher<AppUser>>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
builder.Services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme).Configure<JwtTokenService>((o,jwt)=>{
 o.MapInboundClaims=false; o.TokenValidationParameters=jwt.Validation();
 o.Events=new JwtBearerEvents { OnTokenValidated=async ctx=> {
  var repo=ctx.HttpContext.RequestServices.GetRequiredService<IUserRepository>();
  if(!int.TryParse(ctx.Principal?.FindFirst("sub")?.Value,out var id)) {ctx.Fail("Invalid subject");return;}
  var u=await repo.FindById(id);
  if(u==null || !u.IsActive || u.Role!=ctx.Principal?.FindFirst("role")?.Value) ctx.Fail("Account unavailable or role changed");
 }};
});
builder.Services.AddAuthorization();
builder.Services.AddScoped<ICatalogRepository,CatalogRepository>();
builder.Services.AddScoped<CatalogSearchService>();
builder.Services.AddScoped<ICartRepository,CartRepository>();
builder.Services.AddScoped<CartService>();
builder.Services.AddScoped<OrderService>();
builder.Services.AddScoped<IInventoryRepository,InventoryRepository>();
builder.Services.AddScoped<InventoryService>();
builder.Services.AddScoped<IDashboardRepository,DashboardRepository>();
builder.Services.AddScoped<DashboardService>();
builder.Services.AddProblemDetails(o=>o.CustomizeProblemDetails=ctx=>ctx.ProblemDetails.Extensions["traceId"]=ctx.HttpContext.TraceIdentifier);
builder.Services.AddExceptionHandler<ECommerce.API.Filters.GlobalExceptionHandler>();
builder.Services.AddControllers();
builder.Services.AddScoped<ECommerce.API.Repositories.ICategoryRepository,ECommerce.API.Repositories.CategoryRepository>();
builder.Services.AddScoped<ICategoryService,CategoryService>();
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(
    builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddCors(options => options.AddPolicy("Angular", policy =>
    policy.WithOrigins("http://localhost:4200").AllowAnyHeader().AllowAnyMethod()));
var app = builder.Build();
if(args.Contains("--seed-day3")) {
 if(!app.Environment.IsDevelopment()) throw new InvalidOperationException("Development seed only.");
 await DevUserSeeder.Run(app.Services); return;
}
app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseMiddleware<ECommerce.API.Filters.RequestLoggingMiddleware>();
app.UseCors("Angular");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();

public partial class Program { }
