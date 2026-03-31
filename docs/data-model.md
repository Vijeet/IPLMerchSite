# Data Model

## Entity Relationships

```
Franchise (1) ─── (*) Product
               
Cart (1) ─── (*) CartItem ─── (n) Product

Order (1) ─── (*) OrderItem ─── (n) Product
```

---

## Entities

### Franchise

IPL team information.

| Field | Type | Description |
|-------|------|-------------|
| `Id` | Guid | Primary key |
| `Name` | string (100) | Franchise name (e.g., "Mumbai Indians") |
| `Abbreviation` | string (10) | Short code (e.g., "MI") |
| `LogoUrl` | string (500) | Logo image URL |
| `CreatedAtUtc` | DateTime | Created timestamp |
| `UpdatedAtUtc` | DateTime | Last updated timestamp |

**Index:** None (small table, all franchises fetched on each request)

**Seeded Data:**
- Mumbai Indians (MI)
- Chennai Super Kings (CSK)
- Royal Challengers Bangalore (RCB)
- Kolkata Knight Riders (KKR)
- Delhi Capitals (DC)

---

### Product

Merchandise items.

| Field | Type | Description |
|-------|------|-------------|
| `Id` | Guid | Primary key |
| `Name` | string (150) | Product name |
| `Description` | string (1000) | Detailed description |
| `ProductType` | enum | Jersey, Cap, Flag, AutographedPhoto, Mug, Hoodie, Keychain |
| `FranchiseId` | Guid | Foreign key to Franchise |
| `Franchise` | Franchise | Navigation property |
| `Price` | decimal(18,2) | Unit price in INR |
| `Currency` | string (10) | "INR" |
| `ImageUrl` | string (500) | Product image URL |
| `InventoryCount` | int | Available quantity |
| `IsActive` | bool | Whether product is available for sale |
| `SKU` | string (50) | Stock keeping unit |
| `CreatedAtUtc` | DateTime | Created timestamp |
| `UpdatedAtUtc` | DateTime | Last updated timestamp |

**Indexes:**
- `Name` (for search / like queries)
- `ProductType` (for filtering)
- `FranchiseId` (for franchise filtering and cascading)

**Constraints:**
- `Price` ≥ 0
- `InventoryCount` ≥ 0
- `SKU` unique per product
- Only active products show in API

**Seeded Data:**
- 50+ products across 5 franchises
- Product types distributed evenly
- Prices: 999 to 1490 INR
- Inventory: 20-50 units per product

---

### Cart

User shopping cart.

| Field | Type | Description |
|-------|------|-------------|
| `Id` | Guid | Primary key |
| `UserId` | Guid | Foreign key to user (no User table, just identifier) |
| `Items` | CartItem[] | Navigation property |
| `CreatedAtUtc` | DateTime | Created timestamp |
| `UpdatedAtUtc` | DateTime | Last updated timestamp |

**Indexes:**
- `UserId` (to quickly fetch user's cart)

**Behavior:**
- Cart is auto-created when user first adds an item
- One cart per user (or created on demand)
- Cart persists until checkout

---

### CartItem

Item in user's cart.

| Field | Type | Description |
|-------|------|-------------|
| `Id` | Guid | Primary key |
| `CartId` | Guid | Foreign key to Cart |
| `Cart` | Cart | Navigation property |
| `ProductId` | Guid | Foreign key to Product |
| `Product` | Product | Navigation property |
| `Quantity` | int | Number of units |
| `UnitPrice` | decimal(18,2) | Price at time of adding (snapshot) |
| `CreatedAtUtc` | DateTime | Created timestamp |
| `UpdatedAtUtc` | DateTime | Last updated timestamp |

**Indexes:**
- Composite unique index on `(CartId, ProductId)` (one per product per cart)

**Constraints:**
- `Quantity` > 0 (0 removes item)
- `UnitPrice` stored to maintain price history (price could change in Product table)

---

### Order

Completed order.

| Field | Type | Description |
|-------|------|-------------|
| `Id` | Guid | Primary key |
| `UserId` | Guid | User who placed order |
| `CreatedAtUtc` | DateTime | Order timestamp |
| `UpdatedAtUtc` | DateTime | Last updated timestamp |
| `Status` | enum | Placed, Shipped, Delivered, Cancelled |
| `Subtotal` | decimal(18,2) | Sum of item prices |
| `Total` | decimal(18,2) | Final amount (subtotal + tax; currently same) |
| `Items` | OrderItem[] | Navigation property |

**Indexes:**
- Composite index on `(UserId, CreatedAtUtc)` (for order history queries, sorted by date)

**Behavior:**
- Created by checkout
- Status defaults to "Placed"
- Cart is cleared after order creation

---

### OrderItem

Item in a completed order.

| Field | Type | Description |
|-------|------|-------------|
| `Id` | Guid | Primary key |
| `OrderId` | Guid | Foreign key to Order |
| `Order` | Order | Navigation property |
| `ProductId` | Guid | Foreign key to Product (snapshot) |
| `Product` | Product | Navigation property |
| `Quantity` | int | Number of units ordered |
| `UnitPrice` | decimal(18,2) | Price at time of order (snapshot) |
| `CreatedAtUtc` | DateTime | Created timestamp |
| `UpdatedAtUtc` | DateTime | Last updated timestamp |

**Constraints:**
- `Quantity` > 0
- `UnitPrice` immutable (snapshot of Product.Price at checkout time)

---

## Enums

### ProductType

```csharp
public enum ProductType
{
    Jersey,           // Team jerseys
    Cap,              // Caps/hats
    Flag,             // Team flags
    AutographedPhoto, // Signed player photos
    Mug,              // Team mugs
    Hoodie,           // Team hoodies
    Keychain          // Keychains
}
```

### OrderStatus

```csharp
public enum OrderStatus
{
    Placed,     // Order confirmed, awaiting shipment
    Shipped,    // Shipped to customer
    Delivered,  // Delivered to customer
    Cancelled   // Order cancelled
}
```

---

## Key Design Decisions

### UnitPrice Snapshot

CartItem and OrderItem store `UnitPrice` separately from Product because:
- Product price may change over time
- Orders must preserve the price at checkout time
- Cart shows current product price, not latest if price drops

### Single Cart Per User

- Simple model: one active cart per user
- Checkout creates order and clears cart
- No need for multiple baskets or abandonment tracking (for now)

### No Tax/Shipping

- Current implementation: `Total = Subtotal`
- Future: Add `TaxAmount` and `ShippingAmount` fields to Order

### UserId as Guid, No User Table

- Simplified authentication model (demo purposes)
- Could be extended to JWT with actual User entity
- UserId is just a unique identifier passed in requests

### No Order Item Constraints

- Can order more units than currently in inventory
- Constraint is at checkout time to prevent overselling
- Inventory reduced at checkout; no backorder logic

### Cascading Deletes

- Deleting a Cart cascades to CartItems
- Deleting an Order cascades to OrderItems
- Deleting a Franchise does NOT cascade to Products (optional, error if attempted)

---

## SQL Server Schema Example

```sql
CREATE TABLE Franchises (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Abbreviation NVARCHAR(10) NOT NULL,
    LogoUrl NVARCHAR(500),
    CreatedAtUtc DATETIME2 NOT NULL,
    UpdatedAtUtc DATETIME2 NOT NULL
);

CREATE TABLE Products (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    Name NVARCHAR(150) NOT NULL,
    Description NVARCHAR(MAX) NOT NULL,
    ProductType INT NOT NULL,
    FranchiseId UNIQUEIDENTIFIER NOT NULL,
    Price DECIMAL(18,2) NOT NULL,
    Currency NVARCHAR(10) NOT NULL,
    ImageUrl NVARCHAR(500),
    InventoryCount INT NOT NULL,
    IsActive BIT NOT NULL,
    SKU NVARCHAR(50) NOT NULL UNIQUE,
    CreatedAtUtc DATETIME2 NOT NULL,
    UpdatedAtUtc DATETIME2 NOT NULL,
    FOREIGN KEY (FranchiseId) REFERENCES Franchises(Id),
    INDEX IX_Product_Name (Name),
    INDEX IX_Product_Type (ProductType),
    INDEX IX_Product_FranchiseId (FranchiseId)
);

CREATE TABLE Carts (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    UserId UNIQUEIDENTIFIER NOT NULL,
    CreatedAtUtc DATETIME2 NOT NULL,
    UpdatedAtUtc DATETIME2 NOT NULL,
    INDEX IX_Cart_UserId (UserId)
);

CREATE TABLE CartItems (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    CartId UNIQUEIDENTIFIER NOT NULL,
    ProductId UNIQUEIDENTIFIER NOT NULL,
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(18,2) NOT NULL,
    CreatedAtUtc DATETIME2 NOT NULL,
    UpdatedAtUtc DATETIME2 NOT NULL,
    FOREIGN KEY (CartId) REFERENCES Carts(Id) ON DELETE CASCADE,
    FOREIGN KEY (ProductId) REFERENCES Products(Id),
    UNIQUE INDEX IUX_CartItem_CartId_ProductId (CartId, ProductId)
);

CREATE TABLE Orders (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    UserId UNIQUEIDENTIFIER NOT NULL,
    CreatedAtUtc DATETIME2 NOT NULL,
    UpdatedAtUtc DATETIME2 NOT NULL,
    Status INT NOT NULL,
    Subtotal DECIMAL(18,2) NOT NULL,
    Total DECIMAL(18,2) NOT NULL,
    INDEX IX_Order_UserId_CreatedAtUtc (UserId, CreatedAtUtc)
);

CREATE TABLE OrderItems (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    OrderId UNIQUEIDENTIFIER NOT NULL,
    ProductId UNIQUEIDENTIFIER NOT NULL,
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(18,2) NOT NULL,
    CreatedAtUtc DATETIME2 NOT NULL,
    UpdatedAtUtc DATETIME2 NOT NULL,
    FOREIGN KEY (OrderId) REFERENCES Orders(Id) ON DELETE CASCADE,
    FOREIGN KEY (ProductId) REFERENCES Products(Id)
);
```

---

## Future Extensions

1. **User Entity** - Proper authentication, user profiles
2. **Promotions** - Discount codes, sales
3. **Reviews** - Product ratings, customer feedback
4. **Inventory Audit** - Track stock movements
5. **Payment Records** - Reference to payment provider transaction IDs
6. **Shipping Address** - Store delivery addresses
