namespace ECommerce.API.DTOs;
public record InventoryDto(int InventoryId,int ProductId,string ProductName,int AvailableStock,int ReorderLevel,DateTime LastUpdated,bool IsActive);
public record StockAdjustment(int Quantity);
public record StatusCount(string Status,int Count);
public record ProductSales(int ProductId,string ProductName,long Quantity,decimal Sales);
public record DashboardDto(decimal TotalSales,int TotalOrders,int TotalProducts,int TotalCustomers,List<StatusCount> OrderStatuses,List<ProductSales> ProductSales,int LowStockCount,int OutOfStockCount);
