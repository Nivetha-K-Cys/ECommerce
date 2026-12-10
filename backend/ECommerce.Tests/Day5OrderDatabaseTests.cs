using ECommerce.API.Data;
using ECommerce.API.DTOs;
using ECommerce.API.Models;
using ECommerce.API.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;
namespace ECommerce.Tests;
public sealed class Day5OrderDatabaseTests {
 [Fact] public async Task CheckoutRollbackOwnershipAndCancellation() {
  var cs=Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")??"Server=.\\SQLEXPRESS;Database=ECommerceDB;Trusted_Connection=True;TrustServerCertificate=True;";
  await using var db=new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(cs).Options);
  var tag="day5-db-"+Guid.NewGuid().ToString("N");var email=tag+"@example.test";
  var u=new AppUser{Name="Day5 test",Email=email,PasswordHash="TEST-ONLY-NOT-A-LOGIN-HASH",Role="Customer"};
  var cat=new Category{Name=tag};var p=new Product{Name=tag,Category=cat,Price=25.5m,Stock=5};
  db.AddRange(u,cat,p);await db.SaveChangesAsync();var uid=u.UserId;var pid=p.Id;var cid=cat.Id;
  try {
   var cart=new Cart{UserId=uid,Items=new(){new CartItem{ProductId=pid,Quantity=2}}};db.Carts.Add(cart);await db.SaveChangesAsync();db.ChangeTracker.Clear();
   var svc=new OrderService(db);var req=new CheckoutRequest{DeliveryAddress="123 Test Street, Chennai",PaymentMethod="DemoCard",SimulateFailure=true};
   Assert.Equal(409,(await Assert.ThrowsAsync<CatalogException>(()=>svc.Checkout(uid,req))).Status);
   Assert.Equal(5,await db.Products.Where(x=>x.Id==pid).Select(x=>x.Stock).SingleAsync());
   Assert.Equal(2,await db.CartItems.Where(x=>x.ProductId==pid).Select(x=>x.Quantity).SingleAsync());Assert.False(await db.Orders.AnyAsync(x=>x.UserId==uid));
   req.SimulateFailure=false;var order=await svc.Checkout(uid,req);Assert.Equal(51m,order.TotalAmount);Assert.Equal("Paid",order.PaymentStatus);db.ChangeTracker.Clear();
   Assert.Equal(3,await db.Products.Where(x=>x.Id==pid).Select(x=>x.Stock).SingleAsync());Assert.False(await db.CartItems.AnyAsync(x=>x.ProductId==pid));
   Assert.Single(await svc.History(uid));Assert.Empty(await svc.History(-1));Assert.Equal(404,(await Assert.ThrowsAsync<CatalogException>(()=>svc.Details(-1,order.OrderId))).Status);Assert.Equal(404,(await Assert.ThrowsAsync<CatalogException>(()=>svc.Cancel(-1,order.OrderId))).Status);
   Assert.Equal(400,(await Assert.ThrowsAsync<CatalogException>(()=>svc.Checkout(uid,req))).Status);
   var cancelled=await svc.Cancel(uid,order.OrderId);Assert.Equal("Cancelled",cancelled.OrderStatus);Assert.Equal("Refunded",cancelled.PaymentStatus);db.ChangeTracker.Clear();Assert.Equal(5,await db.Products.Where(x=>x.Id==pid).Select(x=>x.Stock).SingleAsync());Assert.Equal(409,(await Assert.ThrowsAsync<CatalogException>(()=>svc.Cancel(uid,order.OrderId))).Status);
  } finally {
   db.ChangeTracker.Clear();await db.Orders.Where(x=>x.UserId==uid).ExecuteDeleteAsync();await db.Carts.Where(x=>x.UserId==uid).ExecuteDeleteAsync();await db.Customers.Where(x=>x.Email==email).ExecuteDeleteAsync();await db.Products.Where(x=>x.Id==pid).ExecuteDeleteAsync();await db.Categories.Where(x=>x.Id==cid).ExecuteDeleteAsync();await db.Users.Where(x=>x.UserId==uid).ExecuteDeleteAsync();
  }
 }
}
