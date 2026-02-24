namespace OrderService.Services;

public class ProductDto
{
    public int ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQty { get; set; }
    public string? ImageUrl { get; set; }
}

public interface IProductService
{
    Task<ProductDto?> GetProductAsync(int productId);
    Task<bool> ValidateStockAsync(int productId, int quantity);
}
