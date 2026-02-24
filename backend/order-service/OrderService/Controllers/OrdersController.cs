using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderService.Data;
using OrderService.DTOs;
using OrderService.Models;
using OrderService.Services;

namespace OrderService.Controllers;

[ApiController]
[Route("[controller]")]
public class OrdersController : ControllerBase
{
    private readonly OrderDbContext _context;
    private readonly IProductService _productService;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(
        OrderDbContext context,
        IProductService productService,
        ILogger<OrdersController> logger)
    {
        _context = context;
        _productService = productService;
        _logger = logger;
    }

    // POST /orders
    [HttpPost]
    public async Task<ActionResult<Order>> CreateOrder(CreateOrderDto orderDto)
    {
        _logger.LogInformation("Creating order for customer: {CustomerName}", orderDto.CustomerName);

        // Validate products and stock
        foreach (var item in orderDto.OrderItems)
        {
            var isValid = await _productService.ValidateStockAsync(item.ProductId, item.Qty);
            if (!isValid)
            {
                _logger.LogWarning("Stock validation failed for product {ProductId}", item.ProductId);
                return BadRequest(new 
                { 
                    message = $"Product {item.ProductId} is not available or has insufficient stock" 
                });
            }
        }

        // Create order
        var order = new Order
        {
            CustomerName = orderDto.CustomerName,
            OrderDate = DateTime.UtcNow,
            Status = "Pending",
            OrderItems = orderDto.OrderItems.Select(dto => new OrderItem
            {
                ProductId = dto.ProductId,
                Qty = dto.Qty
            }).ToList()
        };

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Order created successfully with ID: {OrderId}", order.OrderId);

        return CreatedAtAction(nameof(GetOrder), new { id = order.OrderId }, order);
    }

    // GET /orders/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<Order>> GetOrder(int id)
    {
        _logger.LogInformation("Retrieving order with ID: {OrderId}", id);
        
        var order = await _context.Orders
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.OrderId == id);

        if (order == null)
        {
            _logger.LogWarning("Order not found with ID: {OrderId}", id);
            return NotFound(new { message = $"Order with ID {id} not found" });
        }

        return order;
    }

    // GET /orders
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Order>>> GetOrders()
    {
        _logger.LogInformation("Retrieving all orders");
        
        var orders = await _context.Orders
            .Include(o => o.OrderItems)
            .ToListAsync();

        return orders;
    }
}
