namespace ECommerce.API.Models;
public sealed class Inventory {
 public int InventoryId {get;set;}
 public int ProductId {get;set;}
 public Product Product {get;set;}=null!;
 public int AvailableStock {get;set;}
 public int ReorderLevel {get;set;}=5;
 public DateTime LastUpdated {get;set;}
}
