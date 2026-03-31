# API Overview

## Base URL

**Local Development:** `https://localhost:7042/api`  
**Production:** `https://<your-app-service>.azurewebsites.net/api`

## Authentication

No authentication required. All requests use a fixed demo user ID:
```
userId = 11111111-1111-1111-1111-111111111111
```

## Response Format

### Success (2xx)
```json
{
  "data": { ... }
}
```

Or direct array/object for simple responses.

### Error (4xx, 5xx)
```json
{
  "type": "https://tools.ietf.org/html/rfc7231",
  "title": "BadRequest",
  "status": 400,
  "detail": "Insufficient inventory"
}
```

---

## Endpoints

### Franchises

#### `GET /api/franchises`

List all IPL franchises.

**Response:**
```json
[
  {
    "id": "11111111-1111-1111-1111-111111111111",
    "name": "Mumbai Indians",
    "abbreviation": "MI",
    "logoUrl": "https://example.com/mi.png"
  }
]
```

---

### Products

#### `GET /api/products`

Paginated product list.

**Query Parameters:**
- `page` (int, default=1)
- `pageSize` (int, default=20)

**Response:**
```json
[
  {
    "id": "22222222-2222-2222-2222-222222222222",
    "name": "MI Jersey",
    "description": "Official Mumbai Indians Jersey",
    "productType": "Jersey",
    "franchiseId": "11111111-1111-1111-1111-111111111111",
    "price": 2999,
    "currency": "INR",
    "imageUrl": "https://example.com/mi-jersey.jpg",
    "inventoryCount": 25,
    "isActive": true,
    "sku": "MI-JERSEY-001"
  }
]
```

#### `GET /api/products/{id}`

Product details.

**Response:**
```json
{
  "id": "22222222-2222-2222-2222-222222222222",
  "name": "MI Jersey",
  "description": "Official Mumbai Indians Jersey",
  "productType": "Jersey",
  "franchiseId": "11111111-1111-1111-1111-111111111111",
  "price": 2999,
  "currency": "INR",
  "imageUrl": "https://example.com/mi-jersey.jpg",
  "inventoryCount": 25,
  "isActive": true,
  "sku": "MI-JERSEY-001"
}
```

#### `GET /api/products/search`

Search products with filters.

**Query Parameters:**
- `q` (string, optional): Search by name/description
- `franchiseId` (guid, optional): Filter by franchise
- `type` (string, optional): Filter by product type (Jersey, Cap, Flag, AutographedPhoto, Mug, Hoodie, Keychain)
- `page` (int, default=1)
- `pageSize` (int, default=20)

**Example:** `/api/products/search?q=jersey&franchiseId=11111111-1111-1111-1111-111111111111&page=1&pageSize=10`

**Response:**
```json
{
  "products": [
    { ... }
  ],
  "total": 5,
  "page": 1,
  "pageSize": 10
}
```

---

### Search

#### `GET /api/search/suggestions`

Get product name suggestions for autocomplete.

**Query Parameters:**
- `q` (string, required): Search query

**Example:** `/api/search/suggestions?q=jer`

**Response:**
```json
[
  "MI Jersey",
  "CSK Jersey",
  "RCB Jersey"
]
```

---

### Cart

#### `GET /api/cart/{userId}`

Get user's shopping cart.

**Response:**
```json
{
  "userId": "11111111-1111-1111-1111-111111111111",
  "items": [
    {
      "productId": "22222222-2222-2222-2222-222222222222",
      "productName": "MI Jersey",
      "unitPrice": 2999,
      "quantity": 2,
      "totalAmount": 5998
    }
  ],
  "total": 5998
}
```

#### `POST /api/cart/{userId}/items`

Add item to cart or increase quantity.

**Request Body:**
```json
{
  "productId": "22222222-2222-2222-2222-222222222222",
  "quantity": 1
}
```

**Response:** (same as GET cart)

**Status Codes:**
- `200` - Success
- `400` - Bad Request (invalid quantity, insufficient inventory, product not found)

#### `PUT /api/cart/{userId}/items/{productId}`

Update item quantity (0 removes item).

**Request Body:**
```json
{
  "productId": "22222222-2222-2222-2222-222222222222",
  "quantity": 3
}
```

**Response:** (same as GET cart)

#### `DELETE /api/cart/{userId}/items/{productId}`

Remove item from cart.

**Status Code:** `204 No Content`

---

### Orders

#### `POST /api/orders/checkout`

Create order from cart items.

**Request Body:**
```json
{
  "userId": "11111111-1111-1111-1111-111111111111"
}
```

**Response:**
```json
{
  "orderId": "33333333-3333-3333-3333-333333333333",
  "userId": "11111111-1111-1111-1111-111111111111",
  "createdAtUtc": "2026-03-31T10:30:00Z",
  "status": "Placed",
  "subtotal": 5998,
  "total": 5998,
  "items": [
    {
      "productId": "22222222-2222-2222-2222-222222222222",
      "productName": "MI Jersey",
      "unitPrice": 2999,
      "quantity": 2,
      "total": 5998
    }
  ]
}
```

**Status Code:** `201 Created`

**Errors:**
- `400` - Cart empty, insufficient inventory, product not found

#### `GET /api/orders/{userId}`

Get order history.

**Response:**
```json
[
  {
    "orderId": "33333333-3333-3333-3333-333333333333",
    "userId": "11111111-1111-1111-1111-111111111111",
    "createdAtUtc": "2026-03-31T10:30:00Z",
    "status": "Placed",
    "subtotal": 5998,
    "total": 5998,
    "items": [ ... ]
  }
]
```

Orders are sorted by creation date (newest first).

#### `GET /api/orders/{userId}/{orderId}`

Get specific order details.

**Response:** (same order object structure)

**Status Code:**
- `200` - Success
- `404` - Order not found or not owned by user

---

## Status Codes Reference

| Code | Meaning |
|------|---------|
| `200` | OK - Request succeeded |
| `201` | Created - Resource created (e.g., order placed) |
| `204` | No Content - Request succeeded, no response body |
| `400` | Bad Request - Invalid input, inventory issue |
| `404` | Not Found - Resource doesn't exist |
| `500` | Internal Server Error - Server error |

---

## Error Handling

All errors return ProblemDetails format:

```json
{
  "type": "https://tools.ietf.org/html/rfc7231",
  "title": "BadRequest",
  "status": 400,
  "detail": "Insufficient inventory for MI Jersey"
}
```

Common errors:
- Product not found
- Cart is empty
- Insufficient inventory
- Item not in cart
- Invalid quantity or request format

---

## Pagination

**Parameters:**
- `page` - 1-based page number
- `pageSize` - Items per page (default 20, max 100)

**Example:**
```
GET /api/products?page=2&pageSize=10
```

Pagination starts at page 1. To get items 11-20, use `page=2&pageSize=10`.

---

## Filtering

### Product Type Values
- `Jersey`
- `Cap`
- `Flag`
- `AutographedPhoto`
- `Mug`
- `Hoodie`
- `Keychain`

### Order Status Values
- `Placed`
- `Shipped`
- `Delivered`
- `Cancelled`

---

## API Documentation

Full interactive Swagger UI available at:
```
https://localhost:7042/swagger
```

Or at:
```
https://<your-domain>/swagger
```

---

## Rate Limiting

No rate limiting in current version. Future versions should implement:
- Per-user limits (e.g., 100 requests per minute)
- Per-endpoint limits
- Backoff strategies
