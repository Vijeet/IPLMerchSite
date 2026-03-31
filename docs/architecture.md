# Architecture

## Layered Architecture Overview

This project follows a **clean, layered monolith** architecture with clear separation of concerns:

```
API Layer (Controllers, Middleware, Swagger)
    ↓
Application Layer (DTOs, Services, Validation)
    ↓
Domain Layer (Entities, Enums, Rules)
    ↓
Infrastructure Layer (DbContext, EF Configurations, Seeding)
```

## Layer Responsibilities

### Domain Layer (`IplMerchStore.Domain`)
- **Pure domain models**: `Franchise`, `Product`, `Cart`, `CartItem`, `Order`, `OrderItem`
- **Enums**: `ProductType`, `OrderStatus`
- **Base entities**: `BaseEntity` with `Id`, `CreatedAtUtc`, `UpdatedAtUtc`
- **No dependencies** on other layers or frameworks
- Contains domain rules encoded in service methods

### Application Layer (`IplMerchStore.Application`)
- **DTOs**: Request/response objects for API (e.g., `ProductDto`, `CartItemRequest`)
- **Service Interfaces**: `IProductService`, `ICartService`, `IOrderService`, `ISearchService`
- **Service Implementations**: Business logic (inventory validation, cart operations, checkout)
- **Validators**: Fluent Validation rules (`CartItemRequestValidator`, `CheckoutRequestValidator`)
- **Pagination**: `ProductSearchQuery` with page/pageSize
- **No EF dependencies**: Services consume repositories, not DbContext directly

### Infrastructure Layer (`IplMerchStore.Infrastructure`)
- **DbContext**: `AppDbContext` with all entity sets
- **EF Configurations**: Fluent API mappings for each entity (foreigh keys, indexes, precision)
- **Data Seeding**: `DbSeeder` populates 5 franchises and 50+ products with realistic data
- **Service Registration**: `ServiceCollectionExtensions` to wire up DI
- **Database Migrations Ready**: Can use `dotnet ef migrations add` for version control

### API Layer (`IplMerchStore.Api`)
- **Controllers**: Thin controllers that delegate to services
  - `FranchisesController`: GET franchises
  - `ProductsController`: GET products, details, search
  - `SearchController`: Suggestions
  - `CartController`: CRUD operations on cart
  - `OrdersController`: Checkout, history
- **Middleware**: `ExceptionHandlingMiddleware` for global error handling with ProblemDetails format
- **Dependency Injection**: Configured in `Program.cs`
- **Swagger/OpenAPI**: Automatic API documentation
- **Health Checks**: `/health` endpoint for monitoring

## Key Design Patterns

### Service Pattern
- Business logic lives in services, not controllers
- Controllers remain thin (dispatch + error handling)
- Services use dependency injection for testability

Example:
```csharp
public class ProductService : IProductService
{
    private readonly AppDbContext _db;
    public async Task<(IEnumerable<ProductDto>, int)> SearchAsync(ProductSearchQuery q) { ... }
}
```

### DTO Pattern
- Domain entities are never exposed to clients
- DTOs are records (immutable, concise syntax)
- Mapping logic in services

Example:
```csharp
public record ProductDto(Guid Id, string Name, decimal Price, ...);
```

### Async/Await Throughout
- All I/O operations use `async Task`
- Services expose async methods
- Controllers properly await

### Dependency Injection
- All dependencies registered in `Program.cs`
- Constructor injection in controllers and services
- No service locator anti-pattern

### Entity Framework Core
- Fluent API for clean, testable configuration
- Migrations can be generated and version-controlled
- InMemory provider for unit tests
- SQL Server for local dev and production

## Data Flow Example: Checkout

```
1. Client calls POST /api/orders/checkout { UserId }
2. OrdersController.Checkout() receives request
3. Controller calls IOrderService.CheckoutAsync(request)
4. Service validates:
   - Cart exists and is not empty
   - All products are in stock
5. Service creates Order entity with OrderItems (snapshot unit prices)
6. Service reduces Product.InventoryCount
7. Service clears CartItems
8. DbContext.SaveChangesAsync() persists changes in one transaction
9. Service converts Order to OrderDto
10. Controller returns 201 Created with order details
```

## Scalability to Azure

### Local Development
- `appsettings.Development.json` uses LocalDB
- Efficient for fast iteration and testing

### Azure Production
- `appsettings.json` has placeholder for Azure SQL connection string
- Environment variables override config for secrets
- App Service can scale horizontally (multiple instances)
- Azure SQL Database provides redundancy

### Configuration Example
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=tcp:server.database.windows.net,1433;Initial Catalog=IplMerchStoreDb;..."
  }
}
```

### Supporting Services
- **Azure App Service**: Host API
- **Azure SQL Database**: Managed relational database
- **Application Insights**: Logging and monitoring
- **Azure Blob Storage**: Future image uploads (placeholder in config)
- **Azure Static Web Apps**: Optional frontend hosting

## Testing Strategy

### Unit Tests
- Services tested in isolation with EF InMemory provider
- Test business logic: search filters, cart operations, checkout validation
- No database I/O, fast execution
- Located in `IplMerchStore.UnitTests`

### Integration Tests
- Full stack tests using `WebApplicationFactory<Program>`
- Test controller endpoints with real DI
- EF InMemory provider for fast test database
- Located in `IplMerchStore.IntegrationTests`

### Example
```csharp
[Fact]
public async Task SearchAsync_ShouldFilterByQueryAndFranchise()
{
    // Arrange: Create in-memory context
    var context = CreateInMemoryContext();
    context.Franchises.Add(franchise);
    context.Products.AddRange(products);
    context.SaveChanges();

    var service = new ProductService(context);

    // Act
    var (results, total) = await service.SearchAsync(query);

    // Assert
    results.Should().ContainSingle(p => p.Name == "Alpha Jersey");
}
```

## No Microservices

**Why not microservices?**
- This is an interview assessment → clarity and simplicity matter
- Monolith is easier to understand and deploy
- Can evolve to microservices later if needed (well-separated concerns make it easy)
- Operational overhead (containers, service discovery) not justified for current scale

**When to split to microservices?**
- Different scaling needs per domain (e.g., products scale faster than orders)
- Team growth requires independent deployment
- Multiple tech stacks needed (some services need different languages/frameworks)

## Avoiding Over-Engineering

- **Repository pattern**: Used minimally; services access DbContext directly when appropriate
- **Dependency injection**: Only where it improves testability (not injecting simple utilities)
- **Abstractions**: Created when they reduce coupling, not for the sake of it
- **Comments**: Only where logic is non-obvious; code is self-documenting

## Code Quality

- **SOLID Principles**: Single responsibility, Dependency Inversion applied
- **Clean Names**: Classes/methods/properties are self-explanatory
- **Validation**: Fluent Validation at service boundary, not scattered
- **Error Handling**: Global middleware catches all exceptions, returns consistent ProblemDetails
- **Logging**: Built-in .NET logging infrastructure (can plug in Serilog, Application Insights later)

## Security Considerations

For a production system, upgrade to:
- JWT authentication instead of fixed userId
- CORS configuration for frontend domain
- Rate limiting on API endpoints
- Input validation on all DTO fields
- SQL Server row-level security for multi-tenant scenarios
- HTTPS enforcement
