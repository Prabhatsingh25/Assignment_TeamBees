using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using OrderService.Controllers;
using OrderService.Data;
using OrderService.DTOs;
using OrderService.Models;
using OrderService.Services;
using Xunit;
using Microsoft.AspNetCore.Mvc;

namespace OrderService.Tests;

public class OrdersControllerTests
{
    private readonly Mock<IProductService> _mockProductService;
    private readonly Mock<ILogger<OrdersController>> _mockLogger;
    private readonly OrderDbContext _context;
    private readonly OrdersController _controller;

    public OrdersControllerTests()
    {
        // Setup in-memory database
        var options = new DbContextOptionsBuilder<OrderDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _context = new OrderDbContext(options);

        // Setup mocks
        _mockProductService = new Mock<IProductService>();
        _mockLogger = new Mock<ILogger<OrdersController>>();

        // Create controller instance
        _controller = new OrdersController(_context, _mockProductService.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task CreateOrder_WithValidProduct_ReturnsCreatedOrder()
    {
        // Arrange
        var orderDto = new CreateOrderDto
        {
            CustomerName = "John Doe",
            OrderItems = new List<OrderItemDto>
            {
                new OrderItemDto { ProductId = 1, Qty = 2 }
            }
        };

        _mockProductService.Setup(x => x.ValidateStockAsync(1, 2))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.CreateOrder(orderDto);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        var order = Assert.IsType<Order>(createdResult.Value);
        Assert.Equal("John Doe", order.CustomerName);
        Assert.Single(order.OrderItems);
        Assert.Equal(1, order.OrderItems[0].ProductId);
        Assert.Equal(2, order.OrderItems[0].Qty);
    }

    [Fact]
    public async Task CreateOrder_WithInsufficientStock_ReturnsBadRequest()
    {
        // Arrange
        var orderDto = new CreateOrderDto
        {
            CustomerName = "Jane Doe",
            OrderItems = new List<OrderItemDto>
            {
                new OrderItemDto { ProductId = 1, Qty = 100 }
            }
        };

        _mockProductService.Setup(x => x.ValidateStockAsync(1, 100))
            .ReturnsAsync(false);

        // Act
        var result = await _controller.CreateOrder(orderDto);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.NotNull(badRequestResult.Value);
    }

    [Fact]
    public async Task CreateOrder_WithMultipleItems_ValidatesAllProducts()
    {
        // Arrange
        var orderDto = new CreateOrderDto
        {
            CustomerName = "Bob Smith",
            OrderItems = new List<OrderItemDto>
            {
                new OrderItemDto { ProductId = 1, Qty = 2 },
                new OrderItemDto { ProductId = 2, Qty = 3 }
            }
        };

        _mockProductService.Setup(x => x.ValidateStockAsync(1, 2))
            .ReturnsAsync(true);
        _mockProductService.Setup(x => x.ValidateStockAsync(2, 3))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.CreateOrder(orderDto);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        var order = Assert.IsType<Order>(createdResult.Value);
        Assert.Equal(2, order.OrderItems.Count);
        
        // Verify all products were validated
        _mockProductService.Verify(x => x.ValidateStockAsync(1, 2), Times.Once);
        _mockProductService.Verify(x => x.ValidateStockAsync(2, 3), Times.Once);
    }

    [Fact]
    public async Task GetOrder_WithExistingId_ReturnsOrder()
    {
        // Arrange
        var order = new Order
        {
            CustomerName = "Test Customer",
            OrderDate = DateTime.UtcNow,
            Status = "Pending",
            OrderItems = new List<OrderItem>
            {
                new OrderItem { ProductId = 1, Qty = 2 }
            }
        };
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.GetOrder(order.OrderId);

        // Assert
        var okResult = Assert.IsType<ActionResult<Order>>(result);
        var returnedOrder = Assert.IsType<Order>(okResult.Value);
        Assert.Equal(order.OrderId, returnedOrder.OrderId);
        Assert.Equal("Test Customer", returnedOrder.CustomerName);
    }

    [Fact]
    public async Task GetOrder_WithNonExistingId_ReturnsNotFound()
    {
        // Act
        var result = await _controller.GetOrder(999);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetOrders_ReturnsAllOrders()
    {
        // Arrange
        var orders = new List<Order>
        {
            new Order
            {
                CustomerName = "Customer 1",
                OrderDate = DateTime.UtcNow,
                Status = "Pending",
                OrderItems = new List<OrderItem>
                {
                    new OrderItem { ProductId = 1, Qty = 2 }
                }
            },
            new Order
            {
                CustomerName = "Customer 2",
                OrderDate = DateTime.UtcNow,
                Status = "Pending",
                OrderItems = new List<OrderItem>
                {
                    new OrderItem { ProductId = 2, Qty = 1 }
                }
            }
        };
        _context.Orders.AddRange(orders);
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.GetOrders();

        // Assert
        var okResult = Assert.IsType<ActionResult<IEnumerable<Order>>>(result);
        var returnedOrders = Assert.IsAssignableFrom<IEnumerable<Order>>(okResult.Value);
        Assert.Equal(2, returnedOrders.Count());
    }
}
