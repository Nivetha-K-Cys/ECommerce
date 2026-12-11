-- Inventory and dashboard practice. Read-only reports; sample UPDATE rolled back.
SELECT i.InventoryId,p.ProductName,i.AvailableStock,i.ReorderLevel,i.LastUpdated FROM dbo.Inventory i JOIN dbo.Products p ON p.ProductId=i.ProductId;
SELECT COALESCE(SUM(o.TotalAmount),0) AS TotalSales FROM dbo.Orders o JOIN dbo.Payments pay ON pay.OrderId=o.OrderId WHERE o.UserId IS NOT NULL AND o.OrderStatus<>'Cancelled' AND pay.PaymentStatus='Paid';
SELECT OrderStatus,COUNT(*) AS OrderCount FROM dbo.Orders WHERE UserId IS NOT NULL GROUP BY OrderStatus;
SELECT p.ProductName,SUM(CONVERT(bigint,oi.Quantity)) AS Units,SUM(oi.UnitPrice*oi.Quantity) AS Sales FROM dbo.OrderItems oi JOIN dbo.Orders o ON o.OrderId=oi.OrderId JOIN dbo.Payments pay ON pay.OrderId=o.OrderId JOIN dbo.Products p ON p.ProductId=oi.ProductId WHERE o.UserId IS NOT NULL AND o.OrderStatus<>'Cancelled' AND pay.PaymentStatus='Paid' GROUP BY p.ProductId,p.ProductName;
SELECT * FROM dbo.Inventory WHERE AvailableStock<=ReorderLevel;
SELECT ProductName FROM dbo.Products WHERE ProductId IN (SELECT ProductId FROM dbo.Inventory WHERE AvailableStock=0);
SELECT p.ProductId FROM dbo.Products p LEFT JOIN dbo.Inventory i ON i.ProductId=p.ProductId WHERE i.InventoryId IS NULL OR p.Stock<>i.AvailableStock;
IF EXISTS (SELECT 1 FROM dbo.Products p LEFT JOIN dbo.Inventory i ON i.ProductId=p.ProductId WHERE i.InventoryId IS NULL OR p.Stock<>i.AvailableStock) THROW 50001, 'Inventory stock mismatch', 1;
-- Example stock adjustment (rolled back; no permanent changes).
BEGIN TRANSACTION;
UPDATE dbo.Products SET Stock=Stock-1 WHERE ProductId=(SELECT MIN(ProductId) FROM dbo.Products WHERE Stock>0) AND Stock>0;
ROLLBACK TRANSACTION;
