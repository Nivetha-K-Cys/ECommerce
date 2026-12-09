namespace ECommerce.API.Services;
// First five fields preserve the Day 1 public catalogue contract.
public record ProductDto(int Id, string Name, decimal Price, int Stock, string Category, int CategoryId = 0, string Description = "", bool IsActive = true);
