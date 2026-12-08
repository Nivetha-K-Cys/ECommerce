# Normalization and constraints
- 1NF: Each field stores one atomic value; each row has an identifier. Products in an order are stored as separate OrderItem rows.
- 2NF: OrderItem attributes such as quantity and historical unit price depend on the order/product pair; product and customer details are separate.
- 3NF: Category name, customer name and email are not duplicated in product/order records. No non-key attribute depends on another non-key attribute in these tables.
- PK: Id in all five tables. FK: Product.CategoryId, Order.CustomerId, OrderItem.OrderId and OrderItem.ProductId.
- Unique: Category.Name, Customer.Email and (OrderId, ProductId). Required strings and non-null columns use NOT NULL. Checks ensure nonnegative stock/price and positive order quantity. EF Core migrations create all tables and constraints.
- Do not manually create the tables before applying the EF migration. `schema.sql` is exported by setup.ps1 for inspection or alternative deployment.
