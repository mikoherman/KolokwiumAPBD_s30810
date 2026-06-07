using Kolokwium.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kolokwium.Data;

public class AppDbContext : DbContext
{
    protected AppDbContext()
    {

    }

    public AppDbContext(DbContextOptions options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasData(new List<User>()
        {
            new User() { UserId = 1, Username = "john_doe", Email = "kowalski@gmail.com", PasswordHash = "abc", CreatedAt = new DateTime(2025, 2, 1)},
            new User() { UserId = 2, Username = "Helena", Email = "helena@gmail.com", PasswordHash = "abc", CreatedAt = new DateTime(2025, 5, 4)}
        });
        modelBuilder.Entity<Product>().HasData(new List<Product>()
        {
            new Product(){ProductId = 1, Name = "Laptop", Description = "Gaming Laptop", Price = 1200, StockQuantity = 15},
            new Product(){ProductId = 2, Name = "Mouse", Description = "Wireless mouse", Price = 25.50M, StockQuantity = 100}
        });
        modelBuilder.Entity<Order>().HasData(new List<Order>()
        {
            new Order() {OrderId = 1, OrderDate = new DateTime(2025, 4, 1), Status = "Completed", TotalAmount = 1250, UserId = 1}
        });
        modelBuilder.Entity<OrderItem>().HasData(new List<OrderItem>()
        {
            new OrderItem(){OrderId = 1, ProductId = 1, Quantity = 1, Price = 1200},
            new OrderItem(){OrderId = 1, ProductId = 2, Quantity = 2, Price = 25}
        });
        modelBuilder.Entity<Payment>().HasData(new List<Payment>()
        {
            new Payment(){PaymentId = 1, PaymentMethod = "Credit Card", Amount = 1250, PaymentStatus = "Paid"}
        });

        base.OnModelCreating(modelBuilder);
    }
}
