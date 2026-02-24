# 🚀 Quick Start Guide

## Fastest Way to Run (Docker Compose)

```bash
# 1. Navigate to backend directory
cd backend

# 2. Start all services
docker-compose up --build

# 3. Access the application
# Frontend: http://localhost:3000
# Product Service Swagger: http://localhost:5001/swagger
# Order Service Swagger: http://localhost:5002/swagger
```

That's it! Docker will:
✅ Build all services
✅ Start SQL Server with databases
✅ Apply migrations automatically
✅ Start Product Service
✅ Start Order Service
✅ Start Angular Frontend

## First Time Setup Notes

**Important:** First build may take 5-10 minutes to:
- Download Docker images
- Build .NET projects
- Install npm packages
- Set up SQL Server

## Common Issues & Solutions

### Issue: Port Already in Use
**Solution:** Stop other services using ports 1433, 3000, 5001, or 5002

```bash
# Windows - Find process using port
netstat -ano | findstr :5001

# Kill process
taskkill /PID <process-id> /F
```

### Issue: SQL Server Not Starting
**Solution:** Ensure Docker has at least 4GB RAM allocated

### Issue: Frontend Can't Connect to Backend
**Solution:** Wait for health checks to pass. Check logs:

```bash
docker-compose logs product-service
docker-compose logs order-service
```

## Testing the Application

### 1. View Products
- Open http://localhost:3000
- You'll see 3 pre-seeded products (Laptop, Mouse, Keyboard)

### 2. Create a Product
- Click "Add Product"
- Fill in: Name, Price, Stock Quantity
- (Optional) Upload an image
- Click "Create Product"

### 3. Place an Order
- Click "Place Order"
- Enter customer name
- Select products and quantities
- Click "Place Order"

### 4. View Order History
- Click "Order History"
- See all placed orders with details

## Stopping the Application

```bash
# Stop services (keeps data)
docker-compose down

# Stop services and remove all data
docker-compose down -v
```

## Running Tests

```bash
cd backend/order-service/OrderService.Tests
dotnet test
```

Expected output: **6 tests passed**

## Need Help?

See the full [README.md](README.md) for:
- Local development setup (without Docker)
- Database migrations
- API documentation
- Architecture details
- Troubleshooting

## API Quick Reference

### Create Product
```bash
curl -X POST http://localhost:5001/products \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Wireless Mouse",
    "price": 29.99,
    "stockQty": 100
  }'
```

### Upload Product Image
```bash
curl -X POST http://localhost:5001/products/1/image \
  -F "image=@/path/to/image.jpg"
```

### Create Order
```bash
curl -X POST http://localhost:5002/orders \
  -H "Content-Type: application/json" \
  -d '{
    "customerName": "John Doe",
    "orderItems": [
      {"productId": 1, "qty": 2}
    ]
  }'
```

### Get All Products
```bash
curl http://localhost:5001/products
```

### Get All Orders
```bash
curl http://localhost:5002/orders
```
