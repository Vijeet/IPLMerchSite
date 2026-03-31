# IPL Merch Store

## Overview

A full-stack ecommerce application for IPL franchise merchandise. Users can browse products, search and filter by franchise and type, add items to cart, place orders, and view order history. Built as a clean modular monolith with ASP.NET Core backend and React frontend.

## Tech Stack

- **Backend:** ASP.NET Core 8 Web API
- **ORM:** Entity Framework Core 8
- **Database:** SQL Server / Azure SQL
- **Frontend:** React 18 + TypeScript + Vite
- **Testing:** xUnit + FluentAssertions + EF InMemory
- **API Documentation:** Swagger/OpenAPI
- **Styling:** Minimal CSS (functional, not design-heavy)

## Features

- ✅ Product list with pagination
- ✅ Product search (by name, franchise, type)
- ✅ Product details page
- ✅ Shopping cart (add, update quantity, remove)
- ✅ Checkout with inventory validation
- ✅ Order history with order details
- ✅ Search suggestions
- ✅ Franchise filtering
- ✅ Product type filtering

## Local Setup

### Prerequisites

- .NET 8 SDK
- Node.js 20+
- SQL Server / LocalDB (or Docker)

### Backend Setup

```bash
cd backend/src/IplMerchStore.Api
dotnet restore
dotnet ef database update --startup-project .
dotnet run
```

API runs on `https://localhost:7042`
Swagger UI: `https://localhost:7042/swagger`

### Frontend Setup

```bash
cd frontend
npm install
npm run dev
```

Frontend runs on `http://localhost:5173`

### Docker (Alternative)

```bash
docker compose up --build
```

This starts:
- SQL Server on `localhost:1433`
- Backend API on `localhost:7042`
- Frontend on `localhost:5173`

## Running Tests

### Unit Tests

```bash
cd backend/tests/IplMerchStore.UnitTests
dotnet test
```

### Integration Tests

```bash
cd backend/tests/IplMerchStore.IntegrationTests
dotnet test
```

## Project Structure

```
ipl-merch-store/
├── backend/
│   ├── src/
│   │   ├── IplMerchStore.Api/         # Controllers, Program.cs, middleware
│   │   ├── IplMerchStore.Application/ # DTOs, services, validation
│   │   ├── IplMerchStore.Domain/      # Entities, enums
│   │   └── IplMerchStore.Infrastructure/ # DbContext, configurations, seeding
│   └── tests/
│       ├── IplMerchStore.UnitTests/
│       └── IplMerchStore.IntegrationTests/
├── frontend/
│   ├── src/
│   │   ├── api/        # API client
│   │   ├── components/ # Reusable components
│   │   ├── hooks/      # React Query hooks
│   │   ├── pages/      # Page components
│   │   ├── types/      # TypeScript types
│   │   └── styles/     # CSS styles
│   ├── package.json
│   ├── vite.config.ts
│   └── tsconfig.json
└── docs/
    ├── architecture.md
    ├── api-overview.md
    └── data-model.md
```

## Key Architecture Decisions

### Layered Monolith
- **Domain Layer:** Entities, enums, base classes
- **Application Layer:** DTOs, service interfaces, business logic, validation
- **Infrastructure Layer:** EF DbContext, configurations, repositories, data seeding
- **API Layer:** Controllers, middleware, dependency injection

### Why This Stack?
- **ASP.NET Core:** Industry-standard, cloud-ready, excellent for enterprise apps
- **EF Core:** Strong ORM with migration support and SQL Server parity for Azure
- **React + TypeScript:** Type-safe frontend with excellent developer experience
- **Modular Monolith:** Easy to understand and maintain, deployable as single unit

### Scalability to Azure
- All configuration is externalized (appsettings.json + environment variables)
- Azure SQL connection strings support
- Application Insights placeholders
- Blob Storage placeholders for future image uploads
- Can be deployed to Azure App Service with Azure SQL Database

## Database Schema

### Entities
- **Franchise:** IPL teams (MI, CSK, RCB, KKR, DC)
- **Product:** Merchandise items (jersey, cap, flag, etc.)
- **Cart:** User shopping carts
- **CartItem:** Items in cart with quantity
- **Order:** Completed orders
- **OrderItem:** Items in order with unit price snapshot

### Indexes
- Product.Name (for search)
- Product.ProductType
- Product.FranchiseId
- Order(UserId, CreatedAtUtc) (for order history queries)

## API Endpoints

### Franchises
- `GET /api/franchises` - List all franchises

### Products
- `GET /api/products` - Paginated product list
- `GET /api/products/{id}` - Product details
- `GET /api/products/search` - Search with filters

### Search
- `GET /api/search/suggestions?q=` - Name suggestions

### Cart
- `GET /api/cart/{userId}` - Get cart
- `POST /api/cart/{userId}/items` - Add item
- `PUT /api/cart/{userId}/items/{productId}` - Update quantity
- `DELETE /api/cart/{userId}/items/{productId}` - Remove item

### Orders
- `POST /api/orders/checkout` - Create order
- `GET /api/orders/{userId}` - Order history
- `GET /api/orders/{userId}/{orderId}` - Order details

## Business Rules

- Product list supports pagination and filtering
- Search supports partial text match on name and description
- Cart prevents adding quantity exceeding inventory
- Checkout validates cart is not empty and inventory is available
- Inventory is reduced upon checkout
- Orders sorted by creation date (newest first)
- Cart is cleared after successful checkout

## Assumptions

- No authentication required; demo userId used (`11111111-1111-1111-1111-111111111111`)
- Product images are external URLs (can be upgraded to Blob Storage)
- No shipping or tax calculations
- Currency is INR
- OrderStatus is simplified (Placed, Shipped, Delivered, Cancelled)

## Future Improvements

- JWT authentication and user accounts
- Promotions and discount codes
- Payment gateway integration (Stripe, Razorpay)
- Real product image uploads to Azure Blob Storage
- Email notifications on order status
- Admin dashboard for inventory management
- Caching layer (Redis) for frequently accessed products
- Rate limiting and API security
- Performance optimization with BFF pattern

## Azure Deployment Notes

### Prerequisites
- Azure Subscription
- Azure App Service (Linux or Windows)
- Azure SQL Database
- Optional: Azure Static Web Apps (for frontend)

### Steps

1. **Create Azure SQL Database**
   - Create server and database
   - Configure firewall rules
   - Get connection string

2. **Update appsettings**
   - Set `ConnectionStrings:DefaultConnection` to Azure SQL connection string
   - Configure Application Insights if desired

3. **Deploy Backend (App Service)**
   ```bash
   dotnet publish -c Release -o ./publish
   # Deploy ./publish to App Service
   ```

4. **Deploy Frontend**
   - Build: `npm run build`
   - Deploy dist/ to Azure Static Web Apps or App Service

5. **Run Migrations**
   - Use Azure CLI or from App Service Kudu console
   ```bash
   dotnet ef database update
   ```

## Development Notes

- Clean Code: Entities are plain DTOs, services contain business logic
- No Over-engineering: Repository pattern used minimally, only where it improves testability
- Validation: Fluent Validation + model validation in controllers
- Error Handling: Global exception middleware with ProblemDetails format
- Logging: Structured logging via .NET logging infrastructure
- Testing: Unit tests use EF InMemory, integration tests use WebApplicationFactory

## License

MIT
