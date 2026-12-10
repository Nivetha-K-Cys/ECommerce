# Day 3: Authentication (08/12/2026)
Same database and repository. Users are separate from Day 1 Customer order records; no new orders/cart changes.
- Models/AppUser.cs and Data/AppDbContext.cs: users, email uniqueness, role constraint.
- DTOs/AuthDtos.cs, Repositories/UserRepository.cs, Services/AuthService.cs: register/login; registration always Customer.
- Services/JwtTokenService.cs: 30-minute signed JWT; signature, issuer, audience and expiration validation.
- Controllers/AuthController.cs: register, login, me, admin, customer. Catalogue GET stays public; POST/PUT/DELETE require Admin.
- frontend/src/app/auth: forms, token storage (sessionStorage), interceptor, guards, lazy nested routes, role portals.
- Tests: xUnit + Moq, Vitest, scripts/test-auth.ps1. Existing catalogue smoke test now requires an admin token.
- Sample development emails admin@example.test and customer@example.test; passwords supplied locally in setup, not in Git.
- JWT signing key is stored using .NET user-secrets (development only). Use HTTPS, a proper identity provider/secure session design, rate limiting and managed secrets for production. This is a local learning application, not production-ready.
- Customer and Admin portals are distinct. Public Home listing and existing cart demo stay unchanged. Logout clears local token; issued tokens expire after 30 minutes.
