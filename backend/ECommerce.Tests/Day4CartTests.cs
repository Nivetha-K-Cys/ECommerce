using ECommerce.API.DTOs;
using ECommerce.API.Models;
using ECommerce.API.Repositories;
using ECommerce.API.Services;
using Moq;
using Xunit;
namespace ECommerce.Tests;
public class Day4CartTests {
 readonly Cart cart=new(){UserId=7};readonly Product product=new(){Id=2,Name="Book",Price=12.50m,Stock=5,Category=new()};readonly Mock<ICartRepository> repo=new();
 public Day4CartTests(){repo.Setup(x=>x.Get(7)).ReturnsAsync(cart);repo.Setup(x=>x.Change(7,It.IsAny<int>(),It.IsAny<bool>(),It.IsAny<Action<Cart,Product?>>())).Returns((int u,int p,bool c,Action<Cart,Product?> a)=>{a(cart,p==2?product:null);return Task.FromResult(cart);});}
 CartService Service=>new(repo.Object);
 [Fact] public async Task Empty()=>Assert.Equal(0m,(await Service.Get(7)).Total);
 [Fact] public async Task AddAndSubtotal(){var c=await Service.Add(7,new(2,2));Assert.Equal(25m,c.Total);Assert.Equal(25m,c.Items[0].Subtotal);}
 [Fact] public async Task DuplicateMerges(){await Service.Add(7,new(2,1));var c=await Service.Add(7,new(2,2));Assert.Single(c.Items);Assert.Equal(3,c.ItemCount);}
 [Fact] public async Task Update(){await Service.Add(7,new(2,1));Assert.Equal(50m,(await Service.Update(7,2,new(4))).Total);}
 [Fact] public async Task Remove(){await Service.Add(7,new(2,1));Assert.Empty((await Service.Remove(7,2)).Items);}
 [Theory][InlineData(0)][InlineData(-1)]public async Task InvalidQuantity(int q)=>Assert.Equal(400,(await Assert.ThrowsAsync<CatalogException>(()=>Service.Add(7,new(2,q)))).Status);
 [Fact] public async Task InvalidUpdate()=>Assert.Equal(400,(await Assert.ThrowsAsync<CatalogException>(()=>Service.Update(7,2,new(0)))).Status);
 [Fact] public async Task InsufficientStock(){await Service.Add(7,new(2,4));Assert.Equal(409,(await Assert.ThrowsAsync<CatalogException>(()=>Service.Add(7,new(2,2)))).Status);}
 [Fact] public async Task Inactive(){product.IsActive=false;Assert.Equal(409,(await Assert.ThrowsAsync<CatalogException>(()=>Service.Add(7,new(2,1)))).Status);}
 [Fact] public async Task MissingProduct()=>Assert.Equal(404,(await Assert.ThrowsAsync<CatalogException>(()=>Service.Add(7,new(99,1)))).Status);
 [Fact] public async Task MissingItem()=>Assert.Equal(404,(await Assert.ThrowsAsync<CatalogException>(()=>Service.Remove(7,2))).Status);
}
