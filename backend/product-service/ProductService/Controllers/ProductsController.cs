using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductService.Data;
using ProductService.Models;
using ProductService.Services;

namespace ProductService.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ProductDbContext _context;
    private readonly IBlobStorageService _blobStorageService;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(
        ProductDbContext context,
        IBlobStorageService blobStorageService,
        ILogger<ProductsController> logger)
    {
        _context = context;
        _blobStorageService = blobStorageService;
        _logger = logger;
    }

    // GET /products
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
    {
        _logger.LogInformation("Retrieving all products");
        return await _context.Products.ToListAsync();
    }

    // GET /products/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<Product>> GetProduct(int id)
    {
        _logger.LogInformation("Retrieving product with ID: {ProductId}", id);
        var product = await _context.Products.FindAsync(id);

        if (product == null)
        {
            _logger.LogWarning("Product not found with ID: {ProductId}", id);
            return NotFound(new { message = $"Product with ID {id} not found" });
        }

        return product;
    }

    // POST /products
    [HttpPost]
    public async Task<ActionResult<Product>> CreateProduct(Product product)
    {
        _logger.LogInformation("Creating new product: {ProductName}", product.Name);
        
        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetProduct), new { id = product.ProductId }, product);
    }

    // PUT /products/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProduct(int id, Product product)
    {
        if (id != product.ProductId)
        {
            return BadRequest(new { message = "Product ID mismatch" });
        }

        _logger.LogInformation("Updating product with ID: {ProductId}", id);
        
        _context.Entry(product).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ProductExists(id))
            {
                _logger.LogWarning("Product not found with ID: {ProductId}", id);
                return NotFound(new { message = $"Product with ID {id} not found" });
            }
            throw;
        }

        return NoContent();
    }

    // DELETE /products/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        _logger.LogInformation("Deleting product with ID: {ProductId}", id);
        
        var product = await _context.Products.FindAsync(id);
        if (product == null)
        {
            _logger.LogWarning("Product not found with ID: {ProductId}", id);
            return NotFound(new { message = $"Product with ID {id} not found" });
        }

        // Delete associated blob if exists (bonus requirement)
        if (!string.IsNullOrEmpty(product.BlobName))
        {
            await _blobStorageService.DeleteImageAsync(product.BlobName);
        }

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // POST /products/{id}/image
    [HttpPost("{id}/image")]
    public async Task<ActionResult<object>> UploadProductImage(int id, IFormFile image)
    {
        _logger.LogInformation("Uploading image for product ID: {ProductId}", id);
        
        var product = await _context.Products.FindAsync(id);
        if (product == null)
        {
            _logger.LogWarning("Product not found with ID: {ProductId}", id);
            return NotFound(new { message = $"Product with ID {id} not found" });
        }

        if (image == null || image.Length == 0)
        {
            return BadRequest(new { message = "No image file provided" });
        }

        // Validate file type
        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
        var extension = Path.GetExtension(image.FileName).ToLowerInvariant();
        if (!allowedExtensions.Contains(extension))
        {
            return BadRequest(new { message = "Invalid file type. Only JPG, PNG, and GIF are allowed" });
        }

        // Delete old blob if exists (bonus requirement)
        if (!string.IsNullOrEmpty(product.BlobName))
        {
            await _blobStorageService.DeleteImageAsync(product.BlobName);
        }

        // Upload new image
        using var stream = image.OpenReadStream();
        var imageUrl = await _blobStorageService.UploadImageAsync(stream, image.FileName);
        
        // Extract blob name from URL
        var blobName = Path.GetFileName(new Uri(imageUrl).LocalPath);

        // Update product
        product.ImageUrl = imageUrl;
        product.BlobName = blobName;
        await _context.SaveChangesAsync();

        _logger.LogInformation("Image uploaded successfully for product ID: {ProductId}, URL: {ImageUrl}", id, imageUrl);

        return Ok(new
        {
            productId = product.ProductId,
            imageUrl = imageUrl,
            message = "Image uploaded successfully"
        });
    }

    private bool ProductExists(int id)
    {
        return _context.Products.Any(e => e.ProductId == id);
    }
}
