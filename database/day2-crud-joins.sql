-- Run after Day2Catalog migration, using SSMS. This practice transaction always rolls back.
USE ECommerceDB;
SET XACT_ABORT ON;
BEGIN TRY
 BEGIN TRANSACTION;
 DECLARE @category int, @product int;
 INSERT INTO dbo.Categories (CategoryName, Description, IsActive) VALUES (CONCAT('Practice-',CONVERT(varchar(36),NEWID())), 'SQL practice', 1);
 SET @category = CONVERT(int,SCOPE_IDENTITY());
 INSERT INTO dbo.Products (ProductName,Description,Price,Stock,CategoryId,IsActive) VALUES ('Practice item','Demo',100.00,5,@category,1);
 SET @product = CONVERT(int,SCOPE_IDENTITY());
 SELECT * FROM dbo.Categories;
 SELECT * FROM dbo.Products WHERE CategoryId=@category;
 UPDATE dbo.Categories SET Description='Updated category' WHERE CategoryId=@category;
 UPDATE dbo.Products SET Price=125.50 WHERE ProductId=@product;
 SELECT p.ProductName,p.Price,c.CategoryName FROM dbo.Products p INNER JOIN dbo.Categories c ON p.CategoryId=c.CategoryId;
 SELECT c.CategoryName,p.ProductName FROM dbo.Categories c LEFT JOIN dbo.Products p ON p.CategoryId=c.CategoryId;
 SELECT c.CategoryName,COUNT(p.ProductId) AS ProductCount FROM dbo.Categories c LEFT JOIN dbo.Products p ON p.CategoryId=c.CategoryId GROUP BY c.CategoryName;
 DELETE FROM dbo.Products WHERE ProductId=@product;
 DELETE FROM dbo.Categories WHERE CategoryId=@category;
 ROLLBACK TRANSACTION;
END TRY
BEGIN CATCH
 IF @@TRANCOUNT>0 ROLLBACK TRANSACTION;
 THROW;
END CATCH;
