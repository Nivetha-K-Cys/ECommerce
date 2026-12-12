using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using ECommerce.API.Data;
using ECommerce.API.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection.Extensions;
using ECommerce.API.Repositories;
using ECommerce.API.DTOs;
using Moq;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
namespace ECommerce.Tests;
[CollectionDefinition("Day7 SQL API",DisableParallelization=true)] public sealed class Day7SqlCollection {}
[Collection("Day7 SQL API")]
public sealed class Day7ApiIntegrationTests {
 private sealed class Factory(string connection,string key):WebApplicationFactory<Program> {
  protected override void ConfigureWebHost(IWebHostBuilder builder) {
   builder.UseEnvironment("Testing");
   builder.ConfigureAppConfiguration((_,config)=>config.AddInMemoryCollection(new Dictionary<string,string?>{{"ConnectionStrings:DefaultConnection",connection},{"Jwt:Key",key}}));
  }
 }
 private static async Task<JsonElement> Call(HttpClient client,HttpMethod method,string path,HttpStatusCode status,object? body=null,string? token=null) {
  using var request=new HttpRequestMessage(method,"/api/"+path);
  if(body is not null)request.Content=JsonContent.Create(body);
  if(token is not null)request.Headers.Authorization=new AuthenticationHeaderValue("Bearer",token);
  using var response=await client.SendAsync(request);
  Assert.Equal(status,response.StatusCode);
  var text=await response.Content.ReadAsStringAsync();
  if(text.Length==0)return default;
  using var json=JsonDocument.Parse(text);
  return json.RootElement.Clone();
 }
 private static string Token(JsonElement v)=>v.GetProperty("token").GetString()!;
 [Fact] public async Task RealSqlApiCustomerAndAdminWorkflow() {
  // Always create an isolated SQL Server database, never use ECommerceDB for this test.
  var cs=new SqlConnectionStringBuilder(Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")??"Server=.\\SQLEXPRESS;Database=master;Trusted_Connection=True;TrustServerCertificate=True;");
  cs.InitialCatalog="ECommerceDay7Api_"+Guid.NewGuid().ToString("N");
  var key=Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(48));
  var password=Guid.NewGuid().ToString("N")+"Aa!9";
  var address="123 Test Street, Chennai 600001";
  using var factory=new Factory(cs.ConnectionString,key);
  using var client=factory.CreateClient();
  await using var scope=factory.Services.CreateAsyncScope();
  var db=scope.ServiceProvider.GetRequiredService<AppDbContext>();
  Assert.Equal(cs.InitialCatalog,db.Database.GetDbConnection().Database);
  await db.Database.MigrateAsync();
  try {
   var admin=new AppUser{Name="Test Admin",Email="admin@day7.test",Role="Admin",IsActive=true};
   admin.PasswordHash=scope.ServiceProvider.GetRequiredService<IPasswordHasher<AppUser>>().HashPassword(admin,password);
   db.Users.Add(admin);await db.SaveChangesAsync();
   var adminToken=Token(await Call(client,HttpMethod.Post,"auth/login",HttpStatusCode.OK,new{email=admin.Email,password}));
   var registration=await Call(client,HttpMethod.Post,"auth/register",HttpStatusCode.Created,new{name="Test Customer",email="customer@day7.test",password,role="Admin"});
   Assert.Equal("Customer",registration.GetProperty("role").GetString());Assert.False(registration.TryGetProperty("passwordHash",out _));
   var customer=Token(await Call(client,HttpMethod.Post,"auth/login",HttpStatusCode.OK,new{email="customer@day7.test",password}));
   var duplicate=await Call(client,HttpMethod.Post,"auth/register",HttpStatusCode.Conflict,new{name="Test Customer",email="customer@day7.test",password});
   Assert.Equal(409,duplicate.GetProperty("status").GetInt32());Assert.True(duplicate.TryGetProperty("traceId",out _));
   await Call(client,HttpMethod.Get,"auth/me",HttpStatusCode.Unauthorized,token:"invalid-token");
   await Call(client,HttpMethod.Get,"admin/inventory",HttpStatusCode.Unauthorized);
   await Call(client,HttpMethod.Get,"admin/dashboard/summary",HttpStatusCode.Forbidden,token:customer);
   await Call(client,HttpMethod.Post,"products",HttpStatusCode.Forbidden,new{},customer);
   await Call(client,HttpMethod.Get,"products/search?page=0",HttpStatusCode.BadRequest);
   var category=await Call(client,HttpMethod.Post,"categories",HttpStatusCode.Created,new{name="Day7 test",description="test",isActive=true},adminToken);
   var cid=category.GetProperty("id").GetInt32();
   var product=await Call(client,HttpMethod.Post,"products",HttpStatusCode.Created,new{name="Day7 test product",description="test",price=25m,stock=5,categoryId=cid,isActive=true},adminToken);
   var pid=product.GetProperty("id").GetInt32();
   await Call(client,HttpMethod.Get,"products/search?keyword=Day7&page=1",HttpStatusCode.OK);
   await Call(client,HttpMethod.Post,$"admin/inventory/{pid}/adjust",HttpStatusCode.Conflict,new{quantity=-6},adminToken);
   await Call(client,HttpMethod.Post,$"admin/inventory/{pid}/adjust",HttpStatusCode.OK,new{quantity=1},adminToken);
   await Call(client,HttpMethod.Post,"cart/items",HttpStatusCode.Conflict,new{productId=pid,quantity=7},customer);
   var cart=await Call(client,HttpMethod.Post,"cart/items",HttpStatusCode.OK,new{productId=pid,quantity=2},customer);Assert.Equal(50m,cart.GetProperty("total").GetDecimal());
   await Call(client,HttpMethod.Post,"orders/checkout",HttpStatusCode.Conflict,new{deliveryAddress=address,paymentMethod="DemoCard",simulateFailure=true},customer);
   async Task CheckStock(int expected){Assert.Equal(expected,await db.Products.AsNoTracking().Where(p=>p.Id==pid).Select(p=>p.Stock).SingleAsync());Assert.Equal(expected,await db.Inventory.AsNoTracking().Where(i=>i.ProductId==pid).Select(i=>i.AvailableStock).SingleAsync());}
   await CheckStock(6);Assert.Empty(await db.Orders.AsNoTracking().ToListAsync());
   var order=await Call(client,HttpMethod.Post,"orders/checkout",HttpStatusCode.Created,new{deliveryAddress=address,paymentMethod="DemoCard",simulateFailure=false},customer);
   var id=order.GetProperty("orderId").GetInt32();Assert.Equal(50m,order.GetProperty("totalAmount").GetDecimal());await CheckStock(4);
   await Call(client,HttpMethod.Get,"orders",HttpStatusCode.OK,token:customer);
   await Call(client,HttpMethod.Post,"auth/register",HttpStatusCode.Created,new{name="Other Customer",email="other@day7.test",password});
   var other=Token(await Call(client,HttpMethod.Post,"auth/login",HttpStatusCode.OK,new{email="other@day7.test",password}));
   await Call(client,HttpMethod.Get,$"orders/{id}",HttpStatusCode.NotFound,token:other);
   var summary=await Call(client,HttpMethod.Get,"admin/dashboard/summary",HttpStatusCode.OK,token:adminToken);Assert.Equal(50m,summary.GetProperty("totalSales").GetDecimal());
   await Call(client,HttpMethod.Post,$"orders/{id}/cancel",HttpStatusCode.OK,new{},customer);await CheckStock(6);
   var after=await Call(client,HttpMethod.Get,"admin/dashboard/summary",HttpStatusCode.OK,token:adminToken);Assert.Equal(0m,after.GetProperty("totalSales").GetDecimal());
   await Call(client,HttpMethod.Get,"admin/orders",HttpStatusCode.OK,token:adminToken);
   await Call(client,HttpMethod.Post,$"orders/{id}/cancel",HttpStatusCode.Conflict,new{},customer);
   // Two simultaneous adjustments of -4: only one may succeed with stock 6.
   async Task<HttpStatusCode> Adjust(){using var req=new HttpRequestMessage(HttpMethod.Post,$"/api/admin/inventory/{pid}/adjust"){Content=JsonContent.Create(new{quantity=-4})};req.Headers.Authorization=new AuthenticationHeaderValue("Bearer",adminToken);using var res=await client.SendAsync(req);return res.StatusCode;}
   var results=await Task.WhenAll(Adjust(),Adjust());Assert.Single(results.Where(x=>x==HttpStatusCode.OK));Assert.Single(results.Where(x=>x==HttpStatusCode.Conflict));await CheckStock(2);
   using var cors=new HttpRequestMessage(HttpMethod.Options,"/api/products");cors.Headers.Add("Origin","http://localhost:4200");cors.Headers.Add("Access-Control-Request-Method","GET");using var preflight=await client.SendAsync(cors);Assert.Equal("http://localhost:4200",Assert.Single(preflight.Headers.GetValues("Access-Control-Allow-Origin")));
   using var denied=new HttpRequestMessage(HttpMethod.Options,"/api/products");denied.Headers.Add("Origin","https://untrusted.example.test");denied.Headers.Add("Access-Control-Request-Method","GET");using var deniedResponse=await client.SendAsync(denied);Assert.False(deniedResponse.Headers.Contains("Access-Control-Allow-Origin"));
   using var broken=factory.WithWebHostBuilder(b=>b.ConfigureTestServices(services=>{
    services.RemoveAll<ICatalogRepository>();var mock=new Mock<ICatalogRepository>();mock.Setup(x=>x.Search(It.IsAny<CatalogQuery>())).ThrowsAsync(new InvalidOperationException("private diagnostic detail"));services.AddSingleton<ICatalogRepository>(mock.Object);
   }));
   using var brokenClient=broken.CreateClient();var error=await Call(brokenClient,HttpMethod.Get,"products/search",HttpStatusCode.InternalServerError);Assert.Equal("An unexpected error occurred.",error.GetProperty("title").GetString());Assert.True(error.TryGetProperty("traceId",out _));Assert.DoesNotContain("private diagnostic detail",error.GetRawText());
  } finally {db.ChangeTracker.Clear();await db.Database.EnsureDeletedAsync();}
 }
}
