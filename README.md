# E_Commerce Backend API - Complete Project Documentation

<p align="left">
  <img src="https://img.shields.io/badge/Language-C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white" alt="C#" />
  <img src="https://img.shields.io/badge/Framework-ASP.NET%20Core-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt="ASP.NET Core" />
  <img src="https://img.shields.io/badge/Runtime-.NET%2010-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET 10" />
  <img src="https://img.shields.io/badge/ORM-Entity%20Framework%20Core-6DB33F?style=for-the-badge&logo=.net&logoColor=white" alt="EF Core" />
  <img src="https://img.shields.io/badge/Database-SQL%20Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white" alt="SQL Server" />
  <img src="https://img.shields.io/badge/Auth-ASP.NET%20Identity-00599C?style=for-the-badge&logo=securityscorecard&logoColor=white" alt="ASP.NET Identity" />
  <img src="https://img.shields.io/badge/API-Swagger%20OpenAPI-85EA2D?style=for-the-badge&logo=swagger&logoColor=black" alt="Swagger OpenAPI" />
  <img src="https://img.shields.io/badge/Testing-xUnit-5C2D91?style=for-the-badge&logo=.net&logoColor=white" alt="xUnit" />
</p>

---

## Project Summary

This project is a layered, controller-based ASP.NET Core Web API for e-commerce operations.  
It follows clean separation between:

- Presentation/API (`E_Commerce.Web`)
- Application logic (`E_Commerce.Application`)
- Domain model/contracts (`E_Commerce.Domain`)
- Data access/infrastructure (`E_Commerce.Infrastructure`)
- Integration tests (`E_Commerce.Web.ApiTests`)

The solution supports product/catalog management, cart and wishlist flows, order processing, payments, coupons, user accounts, role-based authorization, and integration testing via `WebApplicationFactory`.

---

## Developer Profile

- **GitHub:** [Eng-ahmed-dev1](https://github.com/Eng-ahmed-dev1)
- **LinkedIn:** [Ahmed Alaa](https://www.linkedin.com/in/ahmed-alaa-b256a2389)
- **Portfolio:** [eng-ahmed-dev.netlify.app](https://eng-ahmed-dev.netlify.app/)

---

## Solution Structure

### 1) `E_Commerce.Web`
Main API host project.

- ASP.NET Core Web API startup/pipeline
- Controllers (`/api/[controller]`)
- Global exception middleware
- Identity and Authorization setup
- Swagger/OpenAPI

### 2) `E_Commerce.Application`
Business logic and service layer.

- Service interfaces + implementations
- `Result<T>` response pattern
- ViewModels/DTOs and data annotations
- AutoMapper profiles

### 3) `E_Commerce.Domain`
Core business entities and contracts.

- Entities: Product, Category, Cart, CartItem, Order, OrderItem, Payment, Coupon, Review, Wishlist, SystemUsers
- Enums and domain-level contracts
- Repository abstractions and Unit of Work interfaces

### 4) `E_Commerce.Infrastructure`
Persistence and repository implementations.

- `AppDbContext`
- Generic + specialized repositories
- Unit of Work implementation
- EF Core data access logic

### 5) `E_Commerce.Web.ApiTests`
Integration and functional tests.

- `WebApplicationFactory<Program>`
- InMemory database override
- Custom test authentication handler
- End-to-end flow tests

---

## Core Features

### Account & Identity
- User registration
- Login/Logout
- Username/email existence checks
- Identity roles and access policies

### Catalog
- Product CRUD
- Category CRUD
- Product image endpoints
- Product review endpoints

### Cart & Wishlist
- Add/update/remove cart items
- Retrieve cart by user
- Wishlist add/remove/list operations

### Order & Payment
- Order creation and retrieval
- Order item operations
- Payment create/update/delete + retrieval
- Coupon support for discount logic

### Access Management
- Role/permission endpoints
- Role-protected admin actions

---

## API Design & Routing

- Standard API controller pattern:
  - `[ApiController]`
  - `[Route("api/[controller]")]`
- HTTP verbs aligned with resource actions:
  - `GET` (read)
  - `POST` (create/action)
  - `PUT` (update)
  - `DELETE` (remove)
- Root endpoint:
  - Development: redirects to Swagger UI
  - Non-development: returns health-style JSON message

---

## Dependency Injection & Startup Health

The project is configured with required services:

- `AddControllers()`
- `AddEndpointsApiExplorer()`
- `AddSwaggerGen()`
- `AddMemoryCache()`
- `AddHttpContextAccessor()`
- `AddDbContext<AppDbContext>(UseSqlServer(...))`
- ASP.NET Identity + token providers
- Authorization policies
- Application services + repositories + UnitOfWork
- AutoMapper profile scanning from application assembly

---

## Middleware Pipeline

Implemented in production-safe order:

1. Swagger (`Development` only)
2. Global exception middleware
3. HSTS (non-development)
4. HTTPS redirection
5. Authentication
6. Authorization
7. Controller endpoint mapping

This provides clear API behavior and consistent JSON error responses.

---

## Database & EF Core

- Runtime DB provider: SQL Server
- EF Core migrations run safely on startup for relational providers
- Seeding runs in scoped startup block
- Test environment replaces DB provider with EF Core InMemory

---

## Authentication & Authorization

- Uses ASP.NET Identity (`SystemUsers`, `IdentityRole<int>`)
- Role-aware endpoint protection (e.g., admin-only operations)
- Cookies configured for Identity-based auth flow
- Test auth handler simulates bearer identity/roles for integration tests

---

## Testing Strategy

Comprehensive integration suite includes:

- API endpoint coverage (read/write/delete paths)
- Valid and invalid request scenarios
- Not found and edge-case checks
- Unauthorized (`401`) and Forbidden (`403`) checks
- End-to-end business flows:
  - Register/Login/Logout
  - Cart -> Order -> Payment
  - Product/Category/Coupon admin flows
  - Review/Wishlist flows

### Test Stack
- xUnit
- FluentAssertions
- `System.Net.Http.Json`
- `WebApplicationFactory<Program>`
- EF Core InMemory

---

## Swagger & Developer Experience

- Swagger/OpenAPI enabled in Development
- Interactive docs available through Swagger UI
- Useful for quick endpoint exploration and payload validation

---

## Current Strengths

- Layered architecture with clear boundaries
- Production-ready startup and middleware organization
- Centralized error handling
- Identity + role-based security integration
- Strong integration testing foundation
- Easy to extend with additional business modules

---

## Suggested Next Enhancements

1. Introduce JWT bearer flow (if targeting SPA/mobile consumers primarily).
2. Add API versioning strategy.
3. Add health checks and observability endpoints.
4. Harden nullable warnings and package advisories.
5. Add CI pipeline gates for build, test, and static analysis.

---

## Contact

If you'd like to collaborate or discuss this architecture:

- Portfolio: [eng-ahmed-dev.netlify.app](https://eng-ahmed-dev.netlify.app/)
- LinkedIn: [Ahmed Alaa](https://www.linkedin.com/in/ahmed-alaa-b256a2389)
- GitHub: [Eng-ahmed-dev1](https://github.com/Eng-ahmed-dev1)

