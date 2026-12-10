namespace ECommerce.API.Models;
public class Order {
 public int Id {get;set;}
 public int CustomerId {get;set;}
 public Customer Customer {get;set;}=null!;
 public int? UserId {get;set;}
 public DateTime OrderedAt {get;set;}
 public decimal TotalAmount {get;set;}
 public string OrderStatus {get;set;}="Legacy";
 public string DeliveryAddress {get;set;}="";
 public List<OrderItem> Items {get;set;}=new();
 public Payment? Payment {get;set;}
}
