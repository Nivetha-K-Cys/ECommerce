namespace ECommerce.API.Models;
public sealed class Cart {
 public int CartId {get;set;}
 public int UserId {get;set;}
 public List<CartItem> Items {get;set;} = new();
}
