-- Read-only practice queries after Day4Cart migration.
SELECT ProductId, ProductName, Price, Stock FROM dbo.Products WHERE IsActive=1 AND ProductName LIKE N'%book%';
SELECT p.ProductId,p.ProductName,p.Price,c.CategoryName FROM dbo.Products p INNER JOIN dbo.Categories c ON p.CategoryId=c.CategoryId WHERE p.Price BETWEEN 0 AND 2000 ORDER BY p.Price,p.ProductId OFFSET 0 ROWS FETCH NEXT 6 ROWS ONLY;
SELECT c.CartId,c.UserId,i.ProductId,i.Quantity,p.Price,i.Quantity*p.Price AS Subtotal FROM dbo.Carts c LEFT JOIN dbo.CartItems i ON c.CartId=i.CartId LEFT JOIN dbo.Products p ON i.ProductId=p.ProductId;
SELECT c.CartId,c.UserId,COALESCE(SUM(i.Quantity*p.Price),0) AS Total FROM dbo.Carts c LEFT JOIN dbo.CartItems i ON c.CartId=i.CartId LEFT JOIN dbo.Products p ON p.ProductId=i.ProductId GROUP BY c.CartId,c.UserId;
SELECT name FROM sys.indexes WHERE object_id=OBJECT_ID('dbo.Products');
