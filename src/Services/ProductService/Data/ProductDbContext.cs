using Microsoft.EntityFrameworkCore;
using ProductService.Models;

namespace ProductService.Data;

public class ProductDbContext : DbContext
{
    public ProductDbContext(DbContextOptions<ProductDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Price).HasPrecision(18, 2);
        });

        // Seed data for demo - FIX: Use static DateTime values instead of DateTime.UtcNow
        var fixedDate = new DateTime(2025, 12, 12, 10, 0, 0, DateTimeKind.Utc); // Use a single, fixed date

        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Laptop Pro", Description = "High-performance laptop for developers", Price = 1299.99m, StockQuantity = 50, CreatedAt = fixedDate },
            new Product { Id = 2, Name = "Wireless Mouse", Description = "Ergonomic wireless mouse", Price = 49.99m, StockQuantity = 200, CreatedAt = fixedDate },
            new Product { Id = 3, Name = "Mechanical Keyboard", Description = "RGB mechanical keyboard with Cherry MX switches", Price = 149.99m, StockQuantity = 75, CreatedAt = fixedDate },
            new Product { Id = 4, Name = "4K Monitor", Description = "27-inch 4K IPS display", Price = 399.99m, StockQuantity = 30, CreatedAt = fixedDate },
            new Product { Id = 5, Name = "USB-C Hub", Description = "7-in-1 USB-C hub with HDMI", Price = 59.99m, StockQuantity = 150, CreatedAt = fixedDate }
        );
    }
}