using System.ComponentModel.DataAnnotations;

namespace OrderService.DTOs;

public class CreateOrderDto
{
    [Required]
    [StringLength(200)]
    public string CustomerName { get; set; } = string.Empty;
    
    [Required]
    [MinLength(1)]
    public List<OrderItemDto> OrderItems { get; set; } = new();
}

public class OrderItemDto
{
    [Required]
    public int ProductId { get; set; }
    
    [Required]
    [Range(1, int.MaxValue)]
    public int Qty { get; set; }
}
