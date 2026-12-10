# Day 5 — Checkout and order management
Same ECommerceDB, same Git repository. Day 1 already created Orders and OrderItems, so Day 5 extends them, renames their existing ID/date columns, retains CustomerId and its original FK, and adds UserId referencing Users. Existing legacy rows remain Legacy and have no JWT owner; do not expose them to customers. For new orders, a compatibility Customer row is linked by normalized email, while authorization exclusively uses Users.UserId from JWT. Payments has a unique OrderId. No real payments or card data.

## Run
Stop running API and Angular. Commit Day 4 first. Run Day5_01_Create_Files.ps1 from project root; inspect Up migration. Run Day5_02_Migrate_And_Test.ps1 after approval; backup verified before applying migration. Start API on 5050 and Angular on 4200 as before. Run scripts/test-orders.ps1 in another terminal. Test users and products created by smoke test are synthetic and retained for order history; smoke product deactivated afterward. SQL xUnit test uses isolated synthetic rows and deletes them in finally.

## Endpoints
Customer-only: POST /api/orders/checkout {deliveryAddress,paymentMethod,simulateFailure}, GET /api/orders, GET /api/orders/{id}, POST /api/orders/{id}/cancel. Admin-only: GET /api/admin/orders, PUT /api/admin/orders/{id}/status {status}. Payment methods DemoCard, DemoUPI, DemoCash are simulated. Status Placed -> Shipped -> Delivered, or Placed -> Cancelled (refund simulated, restore stock). Price from server, not input. Serializable transaction wraps checkout/cancel and stock changes. Failure after first save is rolled back. Users cannot view/cancel another user's order.

## UI
Customer cart -> checkout -> confirmation -> My Orders -> details/cancel. Admin Orders -> mark shipped/delivered. Login and catalogue unchanged. Checkout uses FormGroup, FormControl, dynamic FormArray address lines, built-in and custom validators. SQL practice: database/day5-order-queries.sql.

## Scope
Local educational simulation, no payment gateway, shipping integration, idempotency key, production observability or real refunds. The current product name is displayed, while historical unit price is captured. A failed payment leaves no order/payment record. Existing legacy orders are preserved but not migrated to new user accounts. A user can review only orders placed under their authenticated account.
