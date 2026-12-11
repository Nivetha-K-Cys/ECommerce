using ECommerce.API.DTOs;using ECommerce.API.Repositories;using ECommerce.API.Services;using ECommerce.API.Controllers;using Microsoft.AspNetCore.Authorization;using Moq;using Xunit;
namespace ECommerce.Tests;
public class Day6InventoryTests {
 readonly Mock<IInventoryRepository> repo=new();
 static InventoryDto Item(int stock)=>new(1,2,"Book",stock,5,DateTime.UtcNow,true);
 [Fact] public async Task List(){repo.Setup(r=>r.GetAll("low")).ReturnsAsync(new List<InventoryDto>{Item(2)});Assert.Single(await new InventoryService(repo.Object).GetAll("low"));}
 [Theory][InlineData(5)][InlineData(-3)] public async Task Adjust(int q){repo.Setup(r=>r.Adjust(2,q)).ReturnsAsync(Item(10+q));Assert.Equal(10+q,(await new InventoryService(repo.Object).Adjust(2,new(q))).AvailableStock);}
 [Fact] public async Task RejectZero(){Assert.Equal(400,(await Assert.ThrowsAsync<CatalogException>(async ()=>{await new InventoryService(repo.Object).Adjust(2,new(0));})).Status);}
 [Fact] public async Task Insufficient(){repo.Setup(r=>r.Adjust(2,-20)).ThrowsAsync(new CatalogException(409,"Stock"));Assert.Equal(409,(await Assert.ThrowsAsync<CatalogException>(()=>new InventoryService(repo.Object).Adjust(2,new(-20)))).Status);}
 [Fact] public void AdminOnly(){foreach(var t in new[]{typeof(InventoryController),typeof(DashboardController)})Assert.Contains(t.GetCustomAttributes(typeof(AuthorizeAttribute),true).Cast<AuthorizeAttribute>(),a=>a.Roles=="Admin");}
 [Fact] public async Task Dashboard(){var r=new Mock<IDashboardRepository>();r.Setup(x=>x.Summary()).ReturnsAsync(new DashboardDto(30m,2,3,4,new(){new("Placed",1),new("Cancelled",1)},new(){new(2,"Book",2,30m)},1,0));var d=await new DashboardService(r.Object).Summary();Assert.Equal(30m,d.TotalSales);Assert.Equal(2,d.TotalOrders);Assert.Equal(30m,d.ProductSales.Single().Sales);}
}

