-- Run after Day5Orders migration in ECommerceDB. Read-only queries + isolated transaction demonstration.
SELECT o.OrderId,o.UserId,o.OrderDate,o.TotalAmount,o.OrderStatus,p.PaymentMethod,p.PaymentStatus FROM dbo.Orders o LEFT JOIN dbo.Payments p ON p.OrderId=o.OrderId ORDER BY o.OrderId DESC;
SELECT i.OrderItemId,i.OrderId,i.ProductId,i.Quantity,i.UnitPrice,i.Quantity*i.UnitPrice AS Subtotal FROM dbo.OrderItems i ORDER BY i.OrderId;
-- ACID: atomicity (all changes or none); consistency (constraints); isolation (concurrent transactions); durability (committed changes persist).
-- Demonstrate transactions using a temporary table, not real customer data.
CREATE TABLE #Day5TransactionDemo (Id int PRIMARY KEY, Value int CHECK(Value>=0));
BEGIN TRANSACTION;
INSERT INTO #Day5TransactionDemo VALUES(1,10);
COMMIT TRANSACTION;
BEGIN TRANSACTION;
UPDATE #Day5TransactionDemo SET Value=20 WHERE Id=1;
ROLLBACK TRANSACTION;
SELECT Value AS Expected10AfterRollback FROM #Day5TransactionDemo;
DROP TABLE #Day5TransactionDemo;
