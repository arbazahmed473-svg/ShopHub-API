using Microsoft.EntityFrameworkCore;
using ShopHub.API.Models;

namespace ShopHub.API.Data;

public class ShopHubDbContext : DbContext
{
    public ShopHubDbContext(DbContextOptions<ShopHubDbContext> options) : base(options) { }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Electronics" },
            new Category { Id = 2, Name = "Books" },
            new Category { Id = 3, Name = "Accessories" });

        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Wireless Mouse", Description = "Ergonomic wireless mouse", Price = 29.99m, Stock = 100, CategoryId = 1 },
            new Product { Id = 2, Name = "Mechanical Keyboard", Description = "RGB mechanical keyboard", Price = 89.99m, Stock = 50, CategoryId = 1 },
            new Product { Id = 3, Name = "Clean Code", Description = "Book by Robert C. Martin", Price = 39.99m, Stock = 200, CategoryId = 2 },
            new Product { Id = 4, Name = "Laptop Stand", Description = "Aluminum adjustable stand", Price = 49.99m, Stock = 75, CategoryId = 3 });
    }
}
