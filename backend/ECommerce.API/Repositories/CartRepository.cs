using System.Data;
using ECommerce.API.Data;
using ECommerce.API.Models;
using ECommerce.API.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
namespace ECommerce.API.Repositories;
public sealed class CartRepository(AppDbContext db):ICartRepository {
 public Task<Cart?> Get(int userId)=>db.Carts.AsNoTracking().Include(c=>c.Items).ThenInclude(i=>i.Product).ThenInclude(p=>p.Category).SingleOrDefaultAsync(c=>c.UserId==userId);
 public async Task<Cart> Change(int userId,int productId,bool create,Action<Cart,Product?> action){
  try {
   await using var transaction=await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
   var cart=await db.Carts.Include(c=>c.Items).ThenInclude(i=>i.Product).ThenInclude(p=>p.Category).SingleOrDefaultAsync(c=>c.UserId==userId);
   if(cart==null){if(!create)throw new CatalogException(404,"Cart item not found.");cart=new Cart{UserId=userId};db.Carts.Add(cart);}
   var product=await db.Products.Include(p=>p.Category).SingleOrDefaultAsync(p=>p.Id==productId);
   action(cart,product);await db.SaveChangesAsync();await transaction.CommitAsync();return cart;
  } catch(DbUpdateException e) when(e.InnerException is SqlException sql && sql.Number is 2601 or 2627 or 547 or 1205){throw new CatalogException(409,"Cart changed concurrently. Refresh and retry.");}
  catch(SqlException e) when(e.Number==1205){throw new CatalogException(409,"Cart changed concurrently. Refresh and retry.");}
 }
}
