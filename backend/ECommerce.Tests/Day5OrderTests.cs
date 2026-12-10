using ECommerce.API.Models;
using ECommerce.API.Services;
using Xunit;
namespace ECommerce.Tests;
public sealed class Day5OrderTests {
 static CartItem Line(int qty=2,int stock=5,bool active=true)=>new(){Quantity=qty,Product=new Product{Id=1,Name="Test",Price=12.50m,Stock=stock,IsActive=active,Category=new Category{IsActive=true}}};
 [Fact] public void CalculatesTotal()=>Assert.Equal(37.50m,OrderRules.ValidateAndTotal(new[]{Line(),Line(1)}));
 [Fact] public void EmptyCart()=>Assert.Equal(400,Assert.Throws<CatalogException>(()=>OrderRules.ValidateAndTotal(Array.Empty<CartItem>())).Status);
 [Theory][InlineData(0)][InlineData(-1)] public void InvalidQuantity(int q)=>Assert.Equal(400,Assert.Throws<CatalogException>(()=>OrderRules.ValidateAndTotal(new[]{Line(q)})).Status);
 [Fact] public void InsufficientStock()=>Assert.Equal(409,Assert.Throws<CatalogException>(()=>OrderRules.ValidateAndTotal(new[]{Line(6)})).Status);
 [Fact] public void InactiveProduct()=>Assert.Equal(409,Assert.Throws<CatalogException>(()=>OrderRules.ValidateAndTotal(new[]{Line(active:false)})).Status);
 [Fact] public void AddressValidation()=>Assert.Equal(400,Assert.Throws<CatalogException>(()=>OrderRules.ValidateCheckout("   ","DemoCard")).Status);
 [Fact] public void PaymentValidation()=>Assert.Equal(400,Assert.Throws<CatalogException>(()=>OrderRules.ValidateCheckout("123 Test street","RealCard")).Status);
 [Fact] public void EligibleCancel()=>OrderRules.CanCancel(new Order{OrderStatus="Placed",Payment=new Payment{PaymentStatus="Paid"}});
 [Theory][InlineData("Shipped")][InlineData("Delivered")][InlineData("Cancelled")] public void CannotCancel(string s)=>Assert.Equal(409,Assert.Throws<CatalogException>(()=>OrderRules.CanCancel(new Order{OrderStatus=s,Payment=new Payment()})).Status);
 [Theory][InlineData("Placed","Shipped")][InlineData("Shipped","Delivered")] public void ValidTransition(string a,string b)=>OrderRules.CanAdvance(a,b);
 [Fact] public void BadTransition()=>Assert.Equal(409,Assert.Throws<CatalogException>(()=>OrderRules.CanAdvance("Placed","Delivered")).Status);
 [Fact] public void HistoricalPrice(){var o=new Order{TotalAmount=20,Items=new(){new OrderItem{Quantity=2,UnitPrice=10,Product=new Product{Name="Test",Price=99}}}};Assert.Equal(20m,OrderService.Map(o).Items.Single().Subtotal);}
}
