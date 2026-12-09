using ECommerce.API.DTOs;
using ECommerce.API.Models;
using ECommerce.API.Repositories;
using ECommerce.API.Services;
using Moq;
using Xunit;
namespace ECommerce.Tests;
public class CategoryServiceTests {
 readonly Mock<ICategoryRepository> repo=new();
 CategoryService Service => new(repo.Object);
 [Fact] public async Task CreateTrimsName() { repo.Setup(x=>x.Add(It.IsAny<Category>())).Callback<Category>(x=>x.Id=3).Returns(Task.CompletedTask); var result=await Service.Create(new(){Name="  Toys  "}); Assert.Equal("Toys",result.Name); Assert.Equal(3,result.Id); }
 [Fact] public async Task ListReturnsItems() { repo.Setup(x=>x.All()).ReturnsAsync(new List<Category>{new(){Id=1,Name="Books"}}); Assert.Equal("Books",Assert.Single(await Service.All()).Name); }
 [Fact] public async Task GetReturnsItem() { repo.Setup(x=>x.Find(1)).ReturnsAsync(new Category{Id=1,Name="Books"}); Assert.Equal(1,(await Service.Get(1)).Id); }
 [Fact] public async Task DuplicateRejected() { repo.Setup(x=>x.NameExists("Books",0)).ReturnsAsync(true); Assert.Equal(409,(await Assert.ThrowsAsync<CatalogException>(()=>Service.Create(new(){Name="Books"}))).Status); repo.Verify(x=>x.Add(It.IsAny<Category>()),Times.Never); }
 [Fact] public async Task BlankRejected() { Assert.Equal(400,(await Assert.ThrowsAsync<CatalogException>(()=>Service.Create(new(){Name=" "}))).Status); }
 [Fact] public async Task MissingRejected() { Assert.Equal(404,(await Assert.ThrowsAsync<CatalogException>(()=>Service.Get(99))).Status); }
 [Fact] public async Task UpdateSaves() { repo.Setup(x=>x.Find(1)).ReturnsAsync(new Category{Id=1}); repo.Setup(x=>x.Save()).Returns(Task.CompletedTask); Assert.Equal("New",(await Service.Update(1,new(){Name="New"})).Name); repo.Verify(x=>x.Save(),Times.Once); }
 [Fact] public async Task DeleteRemoves() { var item=new Category{Id=1}; repo.Setup(x=>x.Find(1)).ReturnsAsync(item); repo.Setup(x=>x.Remove(item)).Returns(Task.CompletedTask); await Service.Delete(1); repo.Verify(x=>x.Remove(item),Times.Once); }
 [Fact] public async Task DeleteWithProductsRejected() { repo.Setup(x=>x.Find(1)).ReturnsAsync(new Category{Id=1}); repo.Setup(x=>x.HasProducts(1)).ReturnsAsync(true); Assert.Equal(409,(await Assert.ThrowsAsync<CatalogException>(()=>Service.Delete(1))).Status); }
}
