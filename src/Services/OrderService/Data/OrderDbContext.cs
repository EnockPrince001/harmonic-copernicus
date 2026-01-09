using Microsoft.EntityFrameworkCore;
using OrderService.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace OrderService.Data;

public class OrderDbContext : DbContext
{
    public OrderDbContext(DbContextOptions<OrderDbContext> options) : base(options)
    {
    }

    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.CustomerName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.CustomerEmail).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(50);
            entity.Property(e => e.TotalAmount).HasPrecision(18, 2);
            entity.HasMany(e => e.Items).WithOne().HasForeignKey(i => i.OrderId);
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ProductName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.UnitPrice).HasPrecision(18, 2);
            entity.Ignore(e => e.TotalPrice); // Computed property
        });

        // Seed data for demo - FIX: Use static DateTime values
        var fixedDate = new DateTime(2025, 12, 12, 10, 0, 0, DateTimeKind.Utc);

        modelBuilder.Entity<Order>().HasData(
            new Order { Id = 1, CustomerName = "John Doe", CustomerEmail = "john@example.com", TotalAmount = 1349.98m, Status = "Confirmed", CreatedAt = fixedDate },
            new Order { Id = 2, CustomerName = "Jane Smith", CustomerEmail = "jane@example.com", TotalAmount = 449.98m, Status = "Shipped", CreatedAt = fixedDate },
            new Order { Id = 3, CustomerName = "Bob Wilson", CustomerEmail = "bob@example.com", TotalAmount = 149.99m, Status = "Pending", CreatedAt = fixedDate }
        );

        modelBuilder.Entity<OrderItem>().HasData(
            new OrderItem { Id = 1, OrderId = 1, ProductId = 1, ProductName = "Laptop Pro", Quantity = 1, UnitPrice = 1299.99m },
            new OrderItem { Id = 2, OrderId = 1, ProductId = 2, ProductName = "Wireless Mouse", Quantity = 1, UnitPrice = 49.99m },
            new OrderItem { Id = 3, OrderId = 2, ProductId = 4, ProductName = "4K Monitor", Quantity = 1, UnitPrice = 399.99m },
            new OrderItem { Id = 4, OrderId = 2, ProductId = 2, ProductName = "Wireless Mouse", Quantity = 1, UnitPrice = 49.99m },
            new OrderItem { Id = 5, OrderId = 3, ProductId = 3, ProductName = "Mechanical Keyboard", Quantity = 1, UnitPrice = 149.99m }
        );
    }
}