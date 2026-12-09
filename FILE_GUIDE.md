# File-by-file guide
| File / folder | Purpose |
|---|---|
| backend/ECommerce.API/Models/Category.cs, Product.cs | Separate database entities; Id/Name mapped to requested SQL names |
| Models/Customer.cs, Order.cs, OrderItem.cs | Retained Day 1 entities |
| Data/AppDbContext.cs | DbSets, SQL mappings, seeds, FK and check constraints |
| DTOs/CategoryDto.cs | Category request validation and response DTO |
| DTOs/ProductRequest.cs, ProductDto.cs | Product validation and response (Day 1 compatible) |
| Repositories/ICategoryRepository.cs, CategoryRepository.cs | Category storage abstraction and EF queries |
| Repositories/IProductRepository.cs, ProductRepository.cs | Product storage abstraction and EF queries |
| Services/ICategoryService.cs, CategoryService.cs | Category CRUD, duplicates and FK protection |
| Services/IProductService.cs, ProductService.cs | Product CRUD, price and category checks |
| Services/CatalogException.cs, Filters/CatalogExceptionFilter.cs | Convert known business errors into HTTP responses |
| Controllers/CategoriesController.cs, ProductsController.cs | REST API endpoints |
| Controllers/HealthController.cs | Database connection health |
| Program.cs | DI registrations, CORS and controller routing |
| backend/ECommerce.Tests/FoundationTests.cs | Day 1 tests retained |
| CategoryServiceTests.cs, ProductServiceTests.cs | xUnit and Moq positive and negative CRUD tests |
| frontend/src/app/catalog/models | TypeScript interfaces |
| catalog/services/category.service.ts, product.service.ts | HttpClient GET/POST/PUT/DELETE |
| catalog/services/api.ts | Base URL and error helper |
| catalog/categories/category-management.ts/.html | List and delete categories |
| catalog/categories/add-category.ts, edit-category.ts | Separate route components |
| catalog/categories/category-form.ts/.html | Reusable reactive form |
| catalog/products/product-listing.ts/.html | List, view, edit and delete products |
| catalog/products/add-product.ts, edit-product.ts | Separate add/edit components |
| catalog/products/product-form.ts/.html | Reusable product form and category dropdown |
| catalog/products/product-details.ts/.html | Single product view |
| catalog/shared/active.directive.ts, status.pipe.ts, message.ts | Reusable directive, pipe and feedback component |
| catalog/catalog.css | Scoped styling for new admin pages |
| catalog/**/*.spec.ts | Vitest component and mocked HTTP tests |
| app.routes.ts, navbar/navbar.ts | Add new admin routes and links |
| home/, header/, product-card/, about/ | Original Day 1 screens and tests |
| database/day2-table-design.sql | Reference catalogue DDL |
| database/day2-crud-joins.sql | Safe rollback CRUD/JOIN exercises |
| database/day2-relationship.md | Updated catalogue ER design |
| setup.ps1, .config/dotnet-tools.json | Original Day 1 setup and EF tooling (retained) |
| Migrations/, database/schema.sql | Retain InitialCreate; generate Day2Catalog migration and schema script, then commit both |
| scripts/test-api.ps1 | Live API CRUD smoke test and cleanup |
