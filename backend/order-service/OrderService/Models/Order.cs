using System.ComponentModel.DataAnnotations;

namespace OrderService.Models;

public class Order
{
    [Key]
    public int OrderId { get; set; }
    
    [Required]
    [StringLength(200)]
    public string CustomerName { get; set; } = string.Empty;
    
    [Required]
    public DateTime OrderDate { get; set; }
    
    [StringLength(50)]
    public string Status { get; set; } = "Pending";
    
    public List<OrderItem> OrderItems { get; set; } = new();
}
