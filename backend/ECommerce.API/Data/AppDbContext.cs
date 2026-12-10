using ECommerce.API.Models;
using Microsoft.EntityFrameworkCore;
namespace ECommerce.API.Data;
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Cart>(c=>{
            c.HasKey(x=>x.CartId); c.HasIndex(x=>x.UserId).IsUnique();
            c.HasOne<AppUser>().WithMany().HasForeignKey(x=>x.UserId).OnDelete(DeleteBehavior.Cascade);
            c.HasMany(x=>x.Items).WithOne().HasForeignKey(x=>x.CartId).OnDelete(DeleteBehavior.Cascade);
        });
        b.Entity<CartItem>(i=>{
            i.HasKey(x=>x.CartItemId); i.HasIndex(x=>new{x.CartId,x.ProductId}).IsUnique();
            i.HasOne(x=>x.Product).WithMany().HasForeignKey(x=>x.ProductId).OnDelete(DeleteBehavior.Restrict);
            i.ToTable(t=>t.HasCheckConstraint("CK_CartItems_Quantity","[Quantity] > 0"));
        });
        b.Entity<Product>().HasIndex(x=>x.Name);
        b.Entity<Product>().HasIndex(x=>x.Price);
        b.Entity<Product>().HasIndex(x=>new{x.CategoryId,x.Price});
        b.Entity<AppUser>(u => {
            u.ToTable("Users", t => t.HasCheckConstraint("CK_Users_Role", "[Role] IN ('Admin','Customer')"));
            u.HasKey(x => x.UserId);
            u.Property(x => x.Name).HasMaxLength(150).IsRequired();
            u.Property(x => x.Email).HasMaxLength(254).IsRequired();
            u.HasIndex(x => x.Email).IsUnique();
            u.Property(x => x.PasswordHash).HasMaxLength(512).IsRequired();
            u.Property(x => x.Role).HasMaxLength(20).IsRequired();
            u.Property(x => x.IsActive).HasDefaultValue(true);
        });
        b.Entity<Category>().Property(x => x.Id).HasColumnName("CategoryId");
        b.Entity<Category>().Property(x => x.Name).HasColumnName("CategoryName").HasMaxLength(100).IsRequired();
        b.Entity<Category>().Property(x => x.Description).HasMaxLength(500).IsRequired();
        b.Entity<Category>().Property(x => x.IsActive).HasDefaultValue(true);
        b.Entity<Product>().Property(x => x.Id).HasColumnName("ProductId");
        b.Entity<Product>().Property(x => x.Name).HasColumnName("ProductName");
        b.Entity<Product>().Property(x => x.Description).HasMaxLength(500).IsRequired();
        b.Entity<Product>().Property(x => x.IsActive).HasDefaultValue(true);
        b.Entity<Category>().HasIndex(x => x.Name).IsUnique();
        b.Entity<Product>().Property(x => x.Name).HasMaxLength(150).IsRequired();
        b.Entity<Product>().Property(x => x.Price).HasPrecision(18, 2);
        b.Entity<Product>().HasOne(x => x.Category).WithMany().HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Product>().ToTable(t => { t.HasCheckConstraint("CK_Products_Price", "[Price] >= 0"); t.HasCheckConstraint("CK_Products_Stock", "[Stock] >= 0"); });
        b.Entity<Customer>().Property(x => x.Name).HasMaxLength(150).IsRequired();
        b.Entity<Customer>().Property(x => x.Email).HasMaxLength(254).IsRequired();
        b.Entity<Customer>().HasIndex(x => x.Email).IsUnique();
        b.Entity<Order>().HasOne(x => x.Customer).WithMany().HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Order>().Property(x => x.OrderedAt).HasDefaultValueSql("SYSUTCDATETIME()");
        b.Entity<OrderItem>().HasOne(x => x.Order).WithMany().HasForeignKey(x => x.OrderId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<OrderItem>().HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<OrderItem>().HasIndex(x => new { x.OrderId, x.ProductId }).IsUnique();
        b.Entity<OrderItem>().Property(x => x.UnitPrice).HasPrecision(18, 2);
        b.Entity<OrderItem>().ToTable(t => { t.HasCheckConstraint("CK_OrderItems_Quantity", "[Quantity] > 0"); t.HasCheckConstraint("CK_OrderItems_UnitPrice", "[UnitPrice] >= 0"); });
        b.Entity<Category>().HasData(new Category { Id = 1, Name = "Electronics" }, new Category { Id = 2, Name = "Books" });
        b.Entity<Product>().HasData(new { Id = 1, Name = "Wireless Mouse", Price = 699m, Stock = 20, CategoryId = 1, Description = "Wireless accessory", IsActive = true }, new { Id = 2, Name = "Notebook", Price = 149m, Stock = 50, CategoryId = 2, Description = "Study notebook", IsActive = true }, new { Id = 3, Name = "Keyboard", Price = 1299m, Stock = 15, CategoryId = 1, Description = "Desktop keyboard", IsActive = true });
    }
}
