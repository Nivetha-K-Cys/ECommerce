using ECommerce.API.Data;
using ECommerce.API.DTOs;
using Microsoft.EntityFrameworkCore;
namespace ECommerce.API.Repositories;
public sealed class DashboardRepository(AppDbContext db):IDashboardRepository {
 public async Task<DashboardDto> Summary(){
  // Net simulated sales: paid, non-cancelled customer orders. Legacy orders excluded.
  var orders=db.Orders.AsNoTracking().Where(o=>o.UserId!=null);
  var paid=orders.Where(o=>o.OrderStatus!="Cancelled"&&o.Payment!=null&&o.Payment.PaymentStatus=="Paid");
  var sales=await paid.SumAsync(o=>(decimal?)o.TotalAmount)??0m;
  var statuses=await orders.GroupBy(o=>o.OrderStatus).OrderBy(g=>g.Key).Select(g=>new StatusCount(g.Key,g.Count())).ToListAsync();
  var products=await db.OrderItems.AsNoTracking().Where(i=>i.Order.UserId!=null&&i.Order.OrderStatus!="Cancelled"&&i.Order.Payment!=null&&i.Order.Payment.PaymentStatus=="Paid").GroupBy(i=>new{i.ProductId,i.Product.Name}).Select(g=>new{g.Key.ProductId,g.Key.Name,Quantity=g.Sum(i=>(long)i.Quantity),Sales=g.Sum(i=>i.UnitPrice*i.Quantity)}).OrderByDescending(x=>x.Sales).ThenBy(x=>x.ProductId).Select(x=>new ProductSales(x.ProductId,x.Name,x.Quantity,x.Sales)).ToListAsync();
  return new(sales,await orders.CountAsync(),await db.Products.CountAsync(),await db.Users.CountAsync(u=>u.Role=="Customer"),statuses,products,await db.Inventory.CountAsync(i=>i.AvailableStock>0&&i.AvailableStock<=i.ReorderLevel),await db.Inventory.CountAsync(i=>i.AvailableStock==0));
 }
}
