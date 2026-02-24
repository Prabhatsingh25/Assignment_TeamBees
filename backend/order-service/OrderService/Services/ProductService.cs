using System.Text.Json;

namespace OrderService.Services;

public class ProductService : IProductService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ProductService> _logger;
    private readonly string _productServiceUrl;

    public ProductService(HttpClient httpClient, IConfiguration configuration, ILogger<ProductService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        _productServiceUrl = configuration["ProductService:Url"] ?? "http://localhost:5001";
    }

    public async Task<ProductDto?> GetProductAsync(int productId)
    {
        try
        {
            var response = await _httpClient.GetAsync($"{_productServiceUrl}/products/{productId}");
            
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Product not found with ID: {ProductId}", productId);
                return null;
            }

            var content = await response.Content.ReadAsStringAsync();
            var product = JsonSerializer.Deserialize<ProductDto>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return product;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving product with ID: {ProductId}", productId);
            return null;
        }
    }

    public async Task<bool> ValidateStockAsync(int productId, int quantity)
    {
        var product = await GetProductAsync(productId);
        
        if (product == null)
        {
            _logger.LogWarning("Product not found for stock validation: {ProductId}", productId);
            return false;
        }

        if (product.StockQty < quantity)
        {
            _logger.LogWarning("Insufficient stock for product {ProductId}. Available: {Available}, Required: {Required}", 
                productId, product.StockQty, quantity);
            return false;
        }

        return true;
    }
}
