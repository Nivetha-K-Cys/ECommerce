using ECommerce.API.Data;
using ECommerce.API.Models;
using ECommerce.API.Services;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;
namespace ECommerce.Tests;
public class FoundationTests
{
    private static AppDbContext Context() => new(new DbContextOptionsBuilder<AppDbContext>()
        .UseSqlServer(Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection") ??
        "Server=.\\SQLEXPRESS;Database=ECommerceDB;Trusted_Connection=True;TrustServerCertificate=True;").Options);
    [Fact] public void ContextUsesSqlServer() { using var db = Context(); Assert.Equal("Microsoft.EntityFrameworkCore.SqlServer", db.Database.ProviderName); }
    [Fact] public void ProductHasCategoryForeignKey() { using var db = Context(); Assert.Contains(db.Model.FindEntityType(typeof(Product))!.GetForeignKeys(), fk => fk.PrincipalEntityType.ClrType == typeof(Category)); }
    [Fact] public void CustomerEmailIsUnique() { using var db = Context(); Assert.Contains(db.Model.FindEntityType(typeof(Customer))!.GetIndexes(), i => i.IsUnique && i.Properties.Any(p => p.Name == nameof(Customer.Email))); }
    [Fact] public async Task ServiceReturnsProducts()
    {
        var items = new List<ProductDto> { new(1, "Mouse", 699m, 10, "Electronics") };
        var repo = new Mock<IProductRepository>(); repo.Setup(r => r.GetAllAsync()).ReturnsAsync(items);
        var service = new ProductService(repo.Object);
        Assert.Equal("Mouse", Assert.Single(await service.GetAllAsync()).Name);
        repo.Verify(r => r.GetAllAsync(), Times.Once);
    }
    [Fact] public async Task DatabaseConnectionAndTablesWork()
    {
        await using var db = Context();
        Assert.True(await db.Database.CanConnectAsync());
        Assert.True(await db.Products.AnyAsync());
    }
}
