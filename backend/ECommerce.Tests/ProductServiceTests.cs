using ECommerce.API.DTOs;
using ECommerce.API.Models;
using ECommerce.API.Repositories;
using ECommerce.API.Services;
using Moq;
using Xunit;
namespace ECommerce.Tests;
public class ProductServiceTests {
 readonly Mock<IProductRepository> repo=new(); readonly Mock<ICategoryRepository> cats=new();
 ProductService Service=>new(repo.Object,cats.Object);
 static ProductRequest Valid()=>new(){Name="Mouse",Price=10,Stock=2,CategoryId=1};
 static Category Cat()=>new(){Id=1,Name="Electronics"};
 [Fact] public async Task CreateMapsCategory() { cats.Setup(x=>x.Find(1)).ReturnsAsync(Cat()); repo.Setup(x=>x.Add(It.IsAny<Product>())).Callback<Product>(x=>x.Id=2).Returns(Task.CompletedTask); var result=await Service.Create(Valid()); Assert.Equal(2,result.Id); Assert.Equal("Electronics",result.Category); }
 [Fact] public async Task NegativePriceRejected() { var r=Valid(); r.Price=-1; Assert.Equal(400,(await Assert.ThrowsAsync<CatalogException>(()=>Service.Create(r))).Status); }
 [Fact] public async Task MissingCategoryRejected() { Assert.Equal(400,(await Assert.ThrowsAsync<CatalogException>(()=>Service.Create(Valid()))).Status); }
 [Fact] public async Task InvalidNameRejected() { var r=Valid(); r.Name=" "; Assert.Equal(400,(await Assert.ThrowsAsync<CatalogException>(()=>Service.Create(r))).Status); }
 [Fact] public async Task InvalidStockRejected() { var r=Valid(); r.Stock=-1; Assert.Equal(400,(await Assert.ThrowsAsync<CatalogException>(()=>Service.Create(r))).Status); }
 [Fact] public async Task MissingProductRejected() { Assert.Equal(404,(await Assert.ThrowsAsync<CatalogException>(()=>Service.Get(9))).Status); }
 [Fact] public async Task GetMapsProduct() { repo.Setup(x=>x.Find(1)).ReturnsAsync(new Product{Id=1,Name="Mouse",Category=Cat(),CategoryId=1}); Assert.Equal("Mouse",(await Service.Get(1)).Name); }
 [Fact] public async Task UpdateSaves() { repo.Setup(x=>x.Find(1)).ReturnsAsync(new Product{Id=1}); cats.Setup(x=>x.Find(1)).ReturnsAsync(Cat()); repo.Setup(x=>x.Save()).Returns(Task.CompletedTask); Assert.Equal(10m,(await Service.Update(1,Valid())).Price); repo.Verify(x=>x.Save(),Times.Once); }
 [Fact] public async Task DeleteRemoves() { var item=new Product{Id=1}; repo.Setup(x=>x.Find(1)).ReturnsAsync(item); repo.Setup(x=>x.Remove(item)).Returns(Task.CompletedTask); await Service.Delete(1); repo.Verify(x=>x.Remove(item),Times.Once); }
 [Fact] public async Task OrderedProductCannotBeDeleted() { repo.Setup(x=>x.Find(1)).ReturnsAsync(new Product{Id=1}); repo.Setup(x=>x.HasOrders(1)).ReturnsAsync(true); Assert.Equal(409,(await Assert.ThrowsAsync<CatalogException>(()=>Service.Delete(1))).Status); }
}
