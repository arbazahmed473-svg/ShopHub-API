# ShopHub API

An **e-commerce backend REST API** demonstrating repository pattern, pagination, search, and order processing.

## Features

- Product catalog with categories
- Pagination and search filtering
- Order creation with stock validation
- Soft delete for products
- Entity Framework Core + SQLite
- Swagger documentation

## Quick Start

```bash
dotnet restore
dotnet run --project ShopHub.API
```

## Sample Requests

### List products (paginated)

```
GET /api/products?page=1&pageSize=10&search=keyboard&categoryId=1
```

### Create order

```json
POST /api/orders
{
  "customerEmail": "client@example.com",
  "items": [
    { "productId": 1, "quantity": 2 },
    { "productId": 3, "quantity": 1 }
  ]
}
```

## Tech Stack

- ASP.NET Core 8
- Entity Framework Core 8
- Repository Pattern
- SQLite

## License

MIT
