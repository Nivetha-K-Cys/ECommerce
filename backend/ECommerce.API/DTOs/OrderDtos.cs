using System.ComponentModel.DataAnnotations;
namespace ECommerce.API.DTOs;
public sealed class CheckoutRequest {
 [Required,StringLength(500,MinimumLength=10)] public string DeliveryAddress {get;set;}="";
 [Required,RegularExpression("^(DemoCard|DemoUPI|DemoCash)$")] public string PaymentMethod {get;set;}="DemoCard";
 public bool SimulateFailure {get;set;}
}
public sealed record OrderStatusRequest([Required] string Status);
public sealed record OrderLineDto(int ProductId,string Name,int Quantity,decimal UnitPrice,decimal Subtotal);
public sealed record OrderDto(int OrderId,DateTime OrderDate,decimal TotalAmount,string OrderStatus,string DeliveryAddress,string PaymentMethod,string PaymentStatus,IReadOnlyList<OrderLineDto> Items);
