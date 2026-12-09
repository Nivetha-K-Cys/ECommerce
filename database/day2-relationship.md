# Day 2 database relationship
```mermaid
erDiagram
 CATEGORIES ||--o{ PRODUCTS : contains
 CATEGORIES {
  int CategoryId PK
  string CategoryName UK
  string Description
  boolean IsActive
 }
 PRODUCTS {
  int ProductId PK
  string ProductName
  string Description
  decimal Price
  int Stock
  int CategoryId FK
  boolean IsActive
 }
```
The one-to-many foreign key prevents orphan products. Category name has a unique index. Names and descriptions are NOT NULL; prices and stock have nonnegative CHECK constraints. Day 1 customer/order relationships are retained. Product deletion is restricted if order items reference it. The original Day 1 ER diagram documents the original schema; this file describes the Day 2 catalogue changes.
