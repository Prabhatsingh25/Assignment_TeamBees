using Microsoft.EntityFrameworkCore;
using ProductService.Models;

namespace ProductService.Data;

public class ProductDbContext : DbContext
{
    public ProductDbContext(DbContextOptions<ProductDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Seed data
        modelBuilder.Entity<Product>().HasData(
            new Product
            {
                ProductId = 1,
                Name = "Laptop",
                Price = 999.99m,
                StockQty = 50
            },
            new Product
            {
                ProductId = 2,
                Name = "Mouse",
                Price = 29.99m,
                StockQty = 200
            },
            new Product
            {
                ProductId = 3,
                Name = "Keyboard",
                Price = 79.99m,
                StockQty = 150
            }
        );
    }
}
