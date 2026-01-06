# 🧾 Orders Management API

A **Clean Architecture–based ASP.NET Core Web API** for managing orders.
---

## ✨ Key Features

* Clean Architecture (Domain / Application / Infrastructure / API)
* EF Core Code First + SQL Server
* Transactional order creation
* Product stock validation & management
* Order lifecycle management (Pending / Paid / Cancelled)
* Global Exception Handling with Middleware
* Swagger UI
* Enums serialized as strings (developer‑friendly API)

---

## 🧱 Solution Structure

```
Solution
 ├─ Orders.Domain          # Entities & Enums
 ├─ Orders.Application     # DTOs, Interfaces, Exceptions
 ├─ Orders.Infrastructure  # EF Core, DbContext, Services
 └─ Orders.API             # Controllers, Middleware, Program.cs
```

---

## 🗄️ Database Schema

**Customer**
Id, FullName, Email, CreatedAt

**Product**
Id, Name, Price, StockQuantity

**Order**
Id, CustomerId, OrderDate, TotalAmount, Status

**OrderItem**
Id, OrderId, ProductId, Quantity, UnitPrice

**Relationships**

* Customer → Orders (1..*)
* Order → OrderItems (1..*)
* Product → OrderItems (1..*)

---

## 🚀 Getting Started

### 1️⃣ Configure Database

Update `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=OrdersDb;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

---

### 2️⃣ Apply Migrations

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

---

### 3️⃣ Run Application

```bash
dotnet run
```

Swagger UI:

```
https://localhost:{port}/swagger
```

---

## 🔌 API Endpoints

### ➕ Create Order

`POST /api/orders`

```json
{
  "customerId": 1,
  "items": [
    { "productId": 2, "quantity": 3 },
    { "productId": 5, "quantity": 1 }
  ]
}
```

---

### 📄 Get Customer Orders

`GET /api/orders/customer/{customerId}`

---

### 🔄 Change Order Status

`PUT /api/orders/{orderId}/status?status=Cancelled`

> When status is **Cancelled**, product stock is automatically restored.

---

## 🛑 Error Handling

All exceptions are handled globally via **custom middleware**.

Example response:

```json
{
  "status": 400,
  "error": "Insufficient stock"
}
```

---

## 🧠 Architecture Notes

* No try/catch blocks in controllers
* Business logic isolated in services
* Domain-driven exceptions
* Centralized and consistent error responses

