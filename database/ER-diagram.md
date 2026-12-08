# E-Commerce ER Diagram

```mermaid
erDiagram
    CATEGORY ||--o{ PRODUCT : contains
    CUSTOMER ||--o{ ORDER : places
    ORDER ||--o{ ORDER_ITEM : contains
    PRODUCT ||--o{ ORDER_ITEM : appears_in
    CATEGORY {
      int Id PK
      string Name UK
    }
    PRODUCT {
      int Id PK
      string Name
      decimal Price
      int Stock
      int CategoryId FK
    }
    CUSTOMER {
      int Id PK
      string Name
      string Email UK
    }
    ORDER {
      int Id PK
      int CustomerId FK
      datetime OrderedAt
    }
    ORDER_ITEM {
      int Id PK
      int OrderId FK
      int ProductId FK
      int Quantity
      decimal UnitPrice
    }
```

The OrderItem junction table resolves the many-to-many relationship between orders and products. Each order/product pair is unique. UnitPrice records the historical purchase price, rather than the current catalog price.
