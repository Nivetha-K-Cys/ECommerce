using ECommerce.API.Data;
using ECommerce.API.DTOs;
using ECommerce.API.Models;
using ECommerce.API.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;
namespace ECommerce.Tests;
[CollectionDefinition("Day6 SQL serial", DisableParallelization=true)] public sealed class Day6SqlCollection {}
[Collection("Day6 SQL serial")] public sealed class Day6InventoryDatabaseTests {
 [Fact] public async Task InventoryFollowsCheckoutRollbackAndCancellation() {
  var cs=Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")??"Server=.\\SQLEXPRESS;Database=ECommerceDB;Trusted_Connection=True;TrustServerCertificate=True;";
  await using var db=new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(cs).Options);
  var tag="day6-db-"+Guid.NewGuid().ToString("N");var email=tag+"@example.test";
  var u=new AppUser{Name="Day5 test",Email=email,PasswordHash="TEST-ONLY-NOT-A-LOGIN-HASH",Role="Customer"};
  var cat=new Category{Name=tag};var p=new Product{Name=tag,Category=cat,Price=25.5m,Stock=5};
  db.AddRange(u,cat,p);await db.SaveChangesAsync();var uid=u.UserId;var pid=p.Id;var cid=cat.Id;
  async Task<int> Stock()=>await db.Inventory.AsNoTracking().Where(x=>x.ProductId==pid).Select(x=>x.AvailableStock).SingleAsync();
  try {
   Assert.Equal(5,await Stock());
   var inv=new InventoryService(new ECommerce.API.Repositories.InventoryRepository(db));
   Assert.Equal(7,(await inv.Adjust(pid,new(2))).AvailableStock);
   Assert.Equal(5,(await inv.Adjust(pid,new(-2))).AvailableStock);
   Assert.Equal(409,(await Assert.ThrowsAsync<CatalogException>(()=>inv.Adjust(pid,new(-6)))).Status);
   db.ChangeTracker.Clear();
   var cart=new Cart{UserId=uid,Items=new(){new CartItem{ProductId=pid,Quantity=2}}};db.Carts.Add(cart);await db.SaveChangesAsync();db.ChangeTracker.Clear();
   var svc=new OrderService(db);var req=new CheckoutRequest{DeliveryAddress="123 Test Street, Chennai",PaymentMethod="DemoCard",SimulateFailure=true};
   Assert.Equal(409,(await Assert.ThrowsAsync<CatalogException>(()=>svc.Checkout(uid,req))).Status);
   Assert.Equal(5,await db.Products.Where(x=>x.Id==pid).Select(x=>x.Stock).SingleAsync());Assert.Equal(5,await Stock());
   Assert.Equal(2,await db.CartItems.Where(x=>x.ProductId==pid).Select(x=>x.Quantity).SingleAsync());Assert.False(await db.Orders.AnyAsync(x=>x.UserId==uid));
   req.SimulateFailure=false;var order=await svc.Checkout(uid,req);Assert.Equal(51m,order.TotalAmount);Assert.Equal("Paid",order.PaymentStatus);db.ChangeTracker.Clear();
   Assert.Equal(3,await db.Products.Where(x=>x.Id==pid).Select(x=>x.Stock).SingleAsync());Assert.Equal(3,await Stock());
   var after=await new ECommerce.API.Repositories.DashboardRepository(db).Summary();Assert.Equal(51m,after.ProductSales.Single(x=>x.ProductId==pid).Sales);Assert.Contains(after.OrderStatuses,x=>x.Status=="Placed"&&x.Count>0);Assert.False(await db.CartItems.AnyAsync(x=>x.ProductId==pid));
   Assert.Single(await svc.History(uid));Assert.Empty(await svc.History(-1));Assert.Equal(404,(await Assert.ThrowsAsync<CatalogException>(()=>svc.Details(-1,order.OrderId))).Status);Assert.Equal(404,(await Assert.ThrowsAsync<CatalogException>(()=>svc.Cancel(-1,order.OrderId))).Status);
   Assert.Equal(400,(await Assert.ThrowsAsync<CatalogException>(()=>svc.Checkout(uid,req))).Status);
   var cancelled=await svc.Cancel(uid,order.OrderId);Assert.Equal("Cancelled",cancelled.OrderStatus);Assert.Equal("Refunded",cancelled.PaymentStatus);db.ChangeTracker.Clear();Assert.Equal(5,await db.Products.Where(x=>x.Id==pid).Select(x=>x.Stock).SingleAsync());Assert.Equal(5,await Stock());Assert.Equal(409,(await Assert.ThrowsAsync<CatalogException>(()=>svc.Cancel(uid,order.OrderId))).Status);Assert.DoesNotContain((await new ECommerce.API.Repositories.DashboardRepository(db).Summary()).ProductSales,x=>x.ProductId==pid);
  } finally {
   db.ChangeTracker.Clear();await db.Orders.Where(x=>x.UserId==uid).ExecuteDeleteAsync();await db.Carts.Where(x=>x.UserId==uid).ExecuteDeleteAsync();await db.Customers.Where(x=>x.Email==email).ExecuteDeleteAsync();await db.Products.Where(x=>x.Id==pid).ExecuteDeleteAsync();await db.Categories.Where(x=>x.Id==cid).ExecuteDeleteAsync();await db.Users.Where(x=>x.UserId==uid).ExecuteDeleteAsync();
  }
 }
}
