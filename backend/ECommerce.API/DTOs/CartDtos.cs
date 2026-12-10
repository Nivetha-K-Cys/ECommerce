namespace ECommerce.API.DTOs;
public record AddCartRequest(int ProductId,int Quantity);
public record QuantityRequest(int Quantity);
public record CartLine(int ProductId,string Name,decimal Price,int Quantity,int Stock,bool Available,decimal Subtotal);
public record CartDto(List<CartLine> Items,int ItemCount,decimal Total);
