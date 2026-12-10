using ECommerce.API.Models;
namespace ECommerce.API.Services;
public static class OrderRules {
 public static decimal ValidateAndTotal(IEnumerable<CartItem> source) {
  var items=source.ToList();if(items.Count==0)throw new CatalogException(400,"Cart is empty.");
  foreach(var i in items){if(i.Quantity<=0)throw new CatalogException(400,"Quantity must be positive.");if(!i.Product.IsActive||!i.Product.Category.IsActive||i.Quantity>i.Product.Stock)throw new CatalogException(409,"Product unavailable or insufficient stock.");}
  var total=items.Sum(i=>i.Quantity*i.Product.Price);if(total>9999999999999999.99m)throw new CatalogException(400,"Order total is too large.");return total;
 }
 public static void ValidateCheckout(string address,string method){if(string.IsNullOrWhiteSpace(address)||address.Trim().Length<10||address.Length>500)throw new CatalogException(400,"Enter a valid delivery address.");if(method is not ("DemoCard" or "DemoUPI" or "DemoCash"))throw new CatalogException(400,"Invalid payment method.");}
 public static void CanCancel(Order order){if(order.OrderStatus!="Placed"||order.Payment?.PaymentStatus!="Paid")throw new CatalogException(409,"Only placed and paid orders can be cancelled.");}
 public static void CanAdvance(string current,string next){if(!((current=="Placed"&&next=="Shipped")||(current=="Shipped"&&next=="Delivered")))throw new CatalogException(409,"Invalid order status transition.");}
}
