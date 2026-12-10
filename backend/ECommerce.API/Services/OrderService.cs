using System.Data;
using ECommerce.API.Data;
using ECommerce.API.DTOs;
using ECommerce.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
namespace ECommerce.API.Services;
public sealed class OrderService(AppDbContext db) {
 IQueryable<Order> WithDetails()=>db.Orders.Include(o=>o.Items).ThenInclude(i=>i.Product).Include(o=>o.Payment);
 public static OrderDto Map(Order o)=>new(o.Id,o.OrderedAt,o.TotalAmount,o.OrderStatus,o.DeliveryAddress,o.Payment?.PaymentMethod??"",o.Payment?.PaymentStatus??"",o.Items.OrderBy(i=>i.Id).Select(i=>new OrderLineDto(i.ProductId,i.Product.Name,i.Quantity,i.UnitPrice,i.UnitPrice*i.Quantity)).ToList());
 public async Task<List<OrderDto>> History(int userId)=>(await WithDetails().AsNoTracking().Where(o=>o.UserId==userId).OrderByDescending(o=>o.OrderedAt).ThenByDescending(o=>o.Id).ToListAsync()).Select(Map).ToList();
 public async Task<OrderDto> Details(int userId,int id)=>Map(await WithDetails().AsNoTracking().SingleOrDefaultAsync(o=>o.Id==id&&o.UserId==userId)??throw new CatalogException(404,"Order not found."));
 public async Task<List<OrderDto>> AdminHistory()=>(await WithDetails().AsNoTracking().Where(o=>o.UserId!=null).OrderByDescending(o=>o.Id).ToListAsync()).Select(Map).ToList();
 async Task<T> Transaction<T>(Func<Task<T>> work){
  await using var tx=await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
  try{var result=await work();await tx.CommitAsync();return result;}
  catch(Exception ex){try{await tx.RollbackAsync();}catch(InvalidOperationException){}catch(SqlException){}db.ChangeTracker.Clear();if((ex is DbUpdateException {InnerException:SqlException sql} && (sql.Number is 1205 or 2601 or 2627 or 547)) || ex is SqlException {Number:1205})throw new CatalogException(409,"Order or stock changed concurrently. Refresh and retry.");throw;}
 }
 public Task<OrderDto> Checkout(int userId,CheckoutRequest request)=>Transaction(async()=>{
  OrderRules.ValidateCheckout(request.DeliveryAddress,request.PaymentMethod);
  var user=await db.Users.SingleOrDefaultAsync(u=>u.UserId==userId&&u.IsActive&&u.Role=="Customer")??throw new CatalogException(403,"Customer account required.");
  var cart=await db.Carts.Include(c=>c.Items).ThenInclude(i=>i.Product).ThenInclude(p=>p.Category).SingleOrDefaultAsync(c=>c.UserId==userId);
  var lines=cart?.Items??new List<CartItem>();var total=OrderRules.ValidateAndTotal(lines);
  // Keep the original Day 1 customer FK; JWT ownership is always the new UserId.
  var legacy=await db.Customers.SingleOrDefaultAsync(c=>c.Email==user.Email);
  if(legacy==null){legacy=new Customer{Name=user.Name,Email=user.Email};db.Customers.Add(legacy);}
  var order=new Order{Customer=legacy,UserId=userId,OrderedAt=DateTime.UtcNow,TotalAmount=total,OrderStatus="Placed",DeliveryAddress=request.DeliveryAddress.Trim()};
  foreach(var line in lines){order.Items.Add(new OrderItem{Product=line.Product,ProductId=line.ProductId,Quantity=line.Quantity,UnitPrice=line.Product.Price});line.Product.Stock-=line.Quantity;}
  db.Orders.Add(order);db.CartItems.RemoveRange(lines);await db.SaveChangesAsync();
  // Failure after writes deliberately exercises rollback, including stock and cart.
  if(request.SimulateFailure)throw new CatalogException(409,"Simulated payment failed. Order was not placed.");
  order.Payment=new Payment{OrderId=order.Id,PaymentMethod=request.PaymentMethod,Amount=total,PaymentStatus="Paid"};db.Payments.Add(order.Payment);await db.SaveChangesAsync();return Map(order);
 });
 public Task<OrderDto> Cancel(int userId,int id)=>Transaction(async()=>{
  var order=await WithDetails().SingleOrDefaultAsync(o=>o.Id==id&&o.UserId==userId)??throw new CatalogException(404,"Order not found.");OrderRules.CanCancel(order);
  foreach(var item in order.Items){if((long)item.Product.Stock+item.Quantity>int.MaxValue)throw new CatalogException(409,"Stock limit exceeded.");item.Product.Stock+=item.Quantity;}
  order.OrderStatus="Cancelled";order.Payment!.PaymentStatus="Refunded";await db.SaveChangesAsync();return Map(order);
 });
 public Task<OrderDto> Advance(int id,string next)=>Transaction(async()=>{
  var order=await WithDetails().SingleOrDefaultAsync(o=>o.Id==id&&o.UserId!=null)??throw new CatalogException(404,"Order not found.");OrderRules.CanAdvance(order.OrderStatus,next);order.OrderStatus=next;await db.SaveChangesAsync();return Map(order);
 });
}
