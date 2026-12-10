using ECommerce.API.DTOs;
using ECommerce.API.Models;
using ECommerce.API.Repositories;
namespace ECommerce.API.Services;
public sealed class CartService(ICartRepository repository){
 public static CartDto Map(Cart? cart){
  var items=cart?.Items.OrderBy(i=>i.ProductId).Select(i=>new CartLine(i.ProductId,i.Product.Name,i.Product.Price,i.Quantity,i.Product.Stock,i.Product.IsActive&&i.Product.Category.IsActive&&i.Quantity<=i.Product.Stock,i.Product.Price*i.Quantity)).ToList()??new List<CartLine>();
  return new(items,items.Sum(i=>i.Quantity),items.Sum(i=>i.Subtotal));
 }
 public async Task<CartDto> Get(int userId)=>Map(await repository.Get(userId));
 static void Positive(int quantity){if(quantity<=0)throw new CatalogException(400,"Quantity must be positive.");}
 static void Stock(Product? p,long quantity){if(p==null)throw new CatalogException(404,"Product not found.");if(!p.IsActive||!p.Category.IsActive||quantity>p.Stock)throw new CatalogException(409,"Product unavailable or insufficient stock.");}
 public async Task<CartDto> Add(int userId,AddCartRequest request){
  Positive(request.Quantity);if(request.ProductId<=0)throw new CatalogException(400,"Invalid product.");
  return Map(await repository.Change(userId,request.ProductId,true,(cart,p)=>{
   var item=cart.Items.SingleOrDefault(x=>x.ProductId==request.ProductId);long quantity=(long)(item?.Quantity??0)+request.Quantity;Stock(p,quantity);
   if(item==null)cart.Items.Add(new CartItem{ProductId=request.ProductId,Product=p!,Quantity=(int)quantity});else item.Quantity=(int)quantity;
  }));
 }
 public async Task<CartDto> Update(int userId,int productId,QuantityRequest request){
  Positive(request.Quantity);
  return Map(await repository.Change(userId,productId,false,(cart,p)=>{
   var item=cart.Items.SingleOrDefault(x=>x.ProductId==productId)??throw new CatalogException(404,"Cart item not found.");Stock(p,request.Quantity);item.Quantity=request.Quantity;
  }));
 }
 public async Task<CartDto> Remove(int userId,int productId)=>Map(await repository.Change(userId,productId,false,(cart,p)=>{
  var item=cart.Items.SingleOrDefault(x=>x.ProductId==productId)??throw new CatalogException(404,"Cart item not found.");cart.Items.Remove(item);
 }));
}
