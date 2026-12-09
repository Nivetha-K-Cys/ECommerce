-- Reference DDL only; EF Core migrations create and update the schema.
-- Do not execute against the EF-managed database (tables already exist).
CREATE TABLE dbo.Categories (
 CategoryId int IDENTITY PRIMARY KEY,
 CategoryName nvarchar(100) NOT NULL UNIQUE,
 Description nvarchar(500) NOT NULL,
 IsActive bit NOT NULL
);
CREATE TABLE dbo.Products (
 ProductId int IDENTITY PRIMARY KEY,
 ProductName nvarchar(150) NOT NULL,
 Description nvarchar(500) NOT NULL,
 Price decimal(18,2) NOT NULL CHECK (Price >= 0),
 Stock int NOT NULL CHECK (Stock >= 0),
 CategoryId int NOT NULL REFERENCES dbo.Categories(CategoryId),
 IsActive bit NOT NULL
);
