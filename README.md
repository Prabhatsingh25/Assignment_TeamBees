# TeamBees Microservices Web Application

A full-stack microservices application built with .NET 8, Angular, MS SQL Server, and Azure Blob Storage integration.

## 📋 Table of Contents

- [Architecture Overview](#architecture-overview)
- [Features](#features)
- [Technology Stack](#technology-stack)
- [Project Structure](#project-structure)
- [Prerequisites](#prerequisites)
- [Running with Docker Compose](#running-with-docker-compose)
- [Running Locally (Without Docker)](#running-locally-without-docker)
- [Database Migrations](#database-migrations)
- [Running Tests](#running-tests)
- [API Documentation](#api-documentation)
- [Assumptions and Tradeoffs](#assumptions-and-tradeoffs)

## 🏗️ Architecture Overview

This application follows a microservices architecture with:

- **Product Service**: Manages product CRUD operations and image uploads to Azure Blob Storage
- **Order Service**: Handles order creation and retrieval with product validation
- **Frontend**: Angular-based web application for user interaction
- **SQL Server**: Separate databases for each microservice
- **Azure Blob Storage**: For product image storage

## ✨ Features

### Product Service
- Complete CRUD operations for products
- Azure Blob Storage integration for product images
- Image upload with automatic URL generation
- Time-limited SAS URLs for secure image access
- Old image deletion when uploading new images
- Swagger UI for API testing
- Serilog logging
- Central exception handling middleware

### Order Service
- Create and retrieve orders
- Product availability and stock validation
- Communication with Product Service via HTTP
- Swagger UI for API testing
- Serilog logging
- Central exception handling middleware
- Comprehensive unit tests (6 tests covering key scenarios)

### Frontend
- Product list with image display
- Create/Edit product with image upload
- Place orders with multiple items
- Order history view
- Responsive UI design
- API integration with both microservices

## 🛠️ Technology Stack

**Backend:**
- .NET 8.0
- Entity Framework Core 8.0
- MS SQL Server 2022
- Azure Blob Storage SDK
- Serilog for logging
- xUnit for testing
- Moq for mocking

**Frontend:**
- Angular 17
- Angular Router
- HttpClient for HTTP requests
- CSS3 for styling

**DevOps:**
- Docker & Docker Compose
- Multi-stage Dockerfiles
- Nginx for frontend serving

## 📁 Project Structure

```
Assignment_TeamBees/
├── backend/
│   ├── product-service/
│   │   └── ProductService/
│   │       ├── Controllers/
│   │       ├── Data/
│   │       ├── Middleware/
│   │       ├── Models/
│   │       ├── Services/
│   │       ├── Migrations/
│   │       ├── Dockerfile
│   │       └── appsettings.json
│   ├── order-service/
│   │   ├── OrderService/
│   │   │   ├── Controllers/
│   │   │   ├── Data/
│   │   │   ├── DTOs/
│   │   │   ├── Middleware/
│   │   │   ├── Models/
│   │   │   ├── Services/
│   │   │   ├── Migrations/
│   │   │   ├── Dockerfile
│   │   │   └── appsettings.json
│   │   └── OrderService.Tests/
│   │       └── OrdersControllerTests.cs
│   └── docker-compose.yml
├── frontend/
│   ├── public/
│   ├── src/
│   │   ├── components/
│   │   ├── services/
│   │   ├── App.js
│   │   └── index.js
│   ├── Dockerfile
│   ├── nginx.conf
│   └── package.json
└── README.md
```

## 📦 Prerequisites

### For Docker (Recommended):
- Docker Desktop (Windows/Mac) or Docker Engine (Linux)
- Docker Compose
- At least 4GB RAM available for Docker

### For Local Development:
- .NET 8 SDK
- Node.js 18+ and npm
- SQL Server 2022 (or SQL Server Express)
- Azure Storage Emulator or Azurite (for blob storage)

## 🚀 Running with Docker Compose

This is the easiest way to run the entire application.

1. **Clone the repository:**
   ```bash
   git clone <repository-url>
   cd Assignment_TeamBees
   ```

2. **Navigate to the backend directory:**
   ```bash
   cd backend
   ```

3. **Start all services:**
   ```bash
   docker-compose up --build
   ```

4. **Wait for all services to start** (first time may take 5-10 minutes for image builds and downloads)

5. **Access the application:**
   - Frontend: http://localhost:3000
   - Product Service Swagger: http://localhost:5001/swagger
   - Order Service Swagger: http://localhost:5002/swagger

6. **Stop all services:**
   ```bash
   docker-compose down
   ```

7. **Stop and remove volumes (clean database):**
   ```bash
   docker-compose down -v
   ```

## 💻 Running Locally (Without Docker)

### 1. Setup SQL Server

Make sure SQL Server is running and create the databases (or let the migrations create them):

```sql
CREATE DATABASE ProductDb;
CREATE DATABASE OrderDb;
```

### 2. Configure Azure Blob Storage

**Option A: Use Azure Storage Emulator/Azurite**

Install and run Azurite:
```bash
npm install -g azurite
azurite --silent --location c:\azurite --debug c:\azurite\debug.log
```

**Option B: Use Azure Cloud Storage**

Update `appsettings.json` in Product Service with your Azure Storage connection string.

### 3. Run Product Service

```bash
cd backend/product-service/ProductService
dotnet restore
dotnet ef database update
dotnet run
```

The service will start on http://localhost:5001 (or as configured).

### 4. Run Order Service

```bash
cd backend/order-service/OrderService
dotnet restore
dotnet ef database update
dotnet run
```

The service will start on http://localhost:5002 (or as configured).

### 5. Run Frontend

```bash
cd frontend
npm install
npm start
```

The Angular application will start on http://localhost:4200.

**Note:** Update the API URLs in `frontend/src/environments/environment.ts` if running on different ports.

## 🗄️ Database Migrations

### Creating New Migrations

**Product Service:**
```bash
cd backend/product-service/ProductService
dotnet ef migrations add <MigrationName>
```

**Order Service:**
```bash
cd backend/order-service/OrderService
dotnet ef migrations add <MigrationName>
```

### Applying Migrations

**Automatic (Recommended):**
Migrations are automatically applied on application startup.

**Manual:**
```bash
dotnet ef database update
```

### Removing Last Migration

```bash
dotnet ef migrations remove
```

## 🧪 Running Tests

### Run All Order Service Tests

```bash
cd backend/order-service/OrderService.Tests
dotnet test
```

### Run Tests with Detailed Output

```bash
dotnet test --verbosity detailed
```

### Run Tests with Coverage (if configured)

```bash
dotnet test /p:CollectCoverage=true
```

### Test Coverage

The Order Service includes 6 unit tests covering:
- ✅ Creating orders with valid products
- ✅ Validating insufficient stock scenarios
- ✅ Multi-item order validation
- ✅ Retrieving existing orders
- ✅ Handling non-existent order requests
- ✅ Listing all orders

## 📚 API Documentation

### Product Service API

**Base URL:** `http://localhost:5001`

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/products` | Get all products |
| GET | `/products/{id}` | Get product by ID |
| POST | `/products` | Create new product |
| PUT | `/products/{id}` | Update product |
| DELETE | `/products/{id}` | Delete product |
| POST | `/products/{id}/image` | Upload product image |

**Sample Product JSON:**
```json
{
  "productId": 0,
  "name": "Laptop",
  "price": 999.99,
  "stockQty": 50
}
```

### Order Service API

**Base URL:** `http://localhost:5002`

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/orders` | Create new order |
| GET | `/orders/{id}` | Get order by ID |
| GET | `/orders` | Get all orders |

**Sample Order JSON:**
```json
{
  "customerName": "John Doe",
  "orderItems": [
    {
      "productId": 1,
      "qty": 2
    }
  ]
}
```

### Testing APIs

Use Swagger UI:
- Product Service: http://localhost:5001/swagger
- Order Service: http://localhost:5002/swagger

Or use Postman, curl, or any HTTP client.

## 🔍 Assumptions and Tradeoffs

### Assumptions

1. **Azure Blob Storage:** 
   - Development uses local storage emulator (Azurite)
   - Container is created automatically if it doesn't exist
   - All image types (JPG, PNG, GIF) are accepted

2. **Database:**
   - Each microservice has its own separate database/schema
   - Connection strings use SQL Server authentication (not Windows authentication)
   - Auto-migrations are enabled for development convenience

3. **Inter-Service Communication:**
   - Order Service communicates with Product Service via HTTP
   - No service discovery mechanism implemented (hardcoded URLs)
   - No retry logic or circuit breakers for resilience

4. **Stock Management:**
   - Stock validation is performed at order creation
   - No stock reservation or inventory deduction implemented
   - Stock quantities are informational only

5. **Security:**
   - No authentication/authorization implemented
   - CORS is wide open for development (AllowAll)
   - Database passwords are in configuration files (for dev only)

### Tradeoffs

1. **Simplicity vs Production-Ready:**
   - **Chosen:** Simple implementation for clarity
   - **Tradeoff:** Missing production features like authentication, rate limiting, caching

2. **Image Storage:**
   - **Chosen:** Azure Blob Storage with URL-only database storage
   - **Benefit:** Scalable, cloud-native approach
   - **Tradeoff:** Requires Azure configuration or emulator setup

3. **Stock Validation:**
   - **Chosen:** Validation-only (no actual stock deduction)
   - **Benefit:** Simpler implementation, no transaction handling needed
   - **Tradeoff:** Not production-ready (race conditions possible)

4. **Testing:**
   - **Chosen:** Unit tests only for Order Service
   - **Benefit:** Fast, isolated tests
   - **Tradeoff:** No integration tests, E2E tests, or Product Service tests

5. **Frontend:**
   - **Chosen:** Basic functional UI with Angular
   - **Benefit:** Demonstrates full-stack capability, TypeScript type safety
   - **Tradeoff:** Minimal styling, basic error handling

6. **Error Handling:**
   - **Chosen:** Central exception middleware + try-catch in controllers
   - **Benefit:** Consistent error responses
   - **Tradeoff:** Generic error messages; could be more specific

7. **Logging:**
   - **Chosen:** Serilog with console and file sinks
   - **Benefit:** Structured logging ready for production
   - **Tradeoff:** File logs in container ephemeral storage (lost on restart)

8. **Docker Setup:**
   - **Chosen:** Multi-stage builds for optimization
   - **Benefit:** Smaller final images
   - **Tradeoff:** Longer initial build time

## 🔧 Configuration

### Environment Variables

**Product Service:**
- `ConnectionStrings__DefaultConnection`: SQL Server connection string
- `AzureBlobStorage__ConnectionString`: Azure Storage connection string
- `AzureBlobStorage__ContainerName`: Blob container name (default: "product-images")

**Order Service:**
- `ConnectionStrings__DefaultConnection`: SQL Server connection string
- `ProductService__Url`: Product Service URL

**Frontend:**
- `REACT_APP_PRODUCT_SERVICE_URL`: Product Service API URL
- `REACT_APP_ORDER_SERVICE_URL`: Order Service API URL

## 📝 Additional Notes

- Seed data is auto-generated for Product Service (3 sample products)
- Logs are written to `logs/` directory in each service
- Database schema is code-first using EF Core migrations
- Frontend uses Angular Router for client-side routing
- Image uploads are limited by max request body size (default 30MB in .NET)

## 🤝 Contributing

This is an assignment project. For any questions or issues, please contact the repository owner.

## 📄 License

This project is for assignment purposes only.
