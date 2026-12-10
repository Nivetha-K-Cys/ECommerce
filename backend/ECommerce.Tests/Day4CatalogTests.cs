using ECommerce.API.DTOs;
using ECommerce.API.Models;
using ECommerce.API.Repositories;
using ECommerce.API.Services;
using Moq;
using Xunit;
namespace ECommerce.Tests;
public class Day4CatalogTests {
 static IQueryable<Product> Data()=>new[]{new Product{Id=1,Name="Mouse",Price=100,CategoryId=1,Category=new(){Name="Electronics"}},new Product{Id=2,Name="Book",Price=50,CategoryId=2,Category=new(){Name="Books"}},new Product{Id=3,Name="Keyboard",Price=200,CategoryId=1,Category=new(){Name="Electronics"}},new Product{Id=4,Name="Hidden",Price=1,IsActive=false,Category=new()}}.AsQueryable();
 [Fact] public void KeywordAndActive()=>Assert.Equal(new[]{1},CatalogRepository.Filter(Data(),new(){Keyword="mouse"}).Select(p=>p.Id));
 [Fact] public void CategoryAndPrice()=>Assert.Equal(new[]{3},CatalogRepository.Filter(Data(),new(){CategoryId=1,MinPrice=150,MaxPrice=300}).Select(p=>p.Id));
 [Fact] public void PriceAndPagination()=>Assert.Equal(new[]{1},CatalogRepository.SortAndPage(CatalogRepository.Filter(Data(),new()),new(){Sort="priceAsc",Page=2,PageSize=1}).Select(p=>p.Id));
 [Fact] public void NameSort()=>Assert.Equal(new[]{1,3,2},CatalogRepository.SortAndPage(CatalogRepository.Filter(Data(),new()),new(){Sort="nameDesc"}).Select(p=>p.Id));
 [Fact] public async Task SearchDelegates(){var repo=new Mock<ICatalogRepository>();var q=new CatalogQuery();repo.Setup(x=>x.Search(q)).ReturnsAsync(new CatalogPage(new(),0,1,6));Assert.Equal(0,(await new CatalogSearchService(repo.Object).Search(q)).Total);repo.Verify(x=>x.Search(q),Times.Once);}
 [Fact] public async Task InvalidPage()=>Assert.Equal(400,(await Assert.ThrowsAsync<CatalogException>(()=>new CatalogSearchService(Mock.Of<ICatalogRepository>()).Search(new(){Page=0}))).Status);
 [Fact] public async Task InvalidPriceRange()=>Assert.Equal(400,(await Assert.ThrowsAsync<CatalogException>(()=>new CatalogSearchService(Mock.Of<ICatalogRepository>()).Search(new(){MinPrice=10,MaxPrice=5}))).Status);
}
