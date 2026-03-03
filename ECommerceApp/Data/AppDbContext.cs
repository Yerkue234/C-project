using Microsoft.EntityFrameworkCore;
using ECommerceApp.Models;
using BCrypt.Net;

namespace ECommerceApp.Data;

public class AppDbContext : DbContext
{
    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<AppUser> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        var dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ecommerce.db");
        options.UseSqlite($"Data Source={dbPath}");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed categories
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Electronics",  Description = "Electronic devices and accessories" },
            new Category { Id = 2, Name = "Clothing",     Description = "Fashion and apparel" },
            new Category { Id = 3, Name = "Books",        Description = "Books and educational material" },
            new Category { Id = 4, Name = "Home & Garden",Description = "Home improvement and garden supplies" },
            new Category { Id = 5, Name = "Sports",       Description = "Sports and fitness equipment" }
        );

        // Seed products
        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Laptop Pro 15\"",    Description = "High-performance laptop", Price = 1299.99m, Stock = 15, CategoryId = 1 },
            new Product { Id = 2, Name = "Wireless Headphones",Description = "Noise-cancelling headphones",  Price = 199.99m, Stock = 30, CategoryId = 1 },
            new Product { Id = 3, Name = "Smart Watch",        Description = "Fitness tracking smart watch",  Price = 249.99m, Stock = 20, CategoryId = 1 },
            new Product { Id = 4, Name = "Men's T-Shirt",      Description = "Cotton casual t-shirt",         Price = 29.99m,  Stock = 100, CategoryId = 2 },
            new Product { Id = 5, Name = "Women's Jeans",      Description = "Slim fit denim jeans",          Price = 59.99m,  Stock = 75, CategoryId = 2 },
            new Product { Id = 6, Name = "C# Programming Guide",Description = "Complete C# reference",        Price = 39.99m,  Stock = 50, CategoryId = 3 },
            new Product { Id = 7, Name = "Coffee Table",       Description = "Modern wooden coffee table",    Price = 149.99m, Stock = 10, CategoryId = 4 },
            new Product { Id = 8, Name = "Yoga Mat",           Description = "Non-slip exercise yoga mat",    Price = 34.99m,  Stock = 60, CategoryId = 5 }
        );

        // Seed users
        modelBuilder.Entity<AppUser>().HasData(
            new AppUser
            {
                Id = 1,
                Username = "admin",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
                Role = UserRole.Admin,
                FullName = "Administrator",
                Email = "admin@ecommerce.com"
            },
            new AppUser
            {
                Id = 2,
                Username = "customer1",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("customer123"),
                Role = UserRole.Customer,
                FullName = "John Doe",
                Email = "john@example.com"
            }
        );

        // Seed a customer record
        modelBuilder.Entity<Customer>().HasData(
            new Customer
            {
                Id = 1,
                FullName = "John Doe",
                Email = "john@example.com",
                Phone = "555-0100",
                Address = "123 Main St, Springfield"
            }
        );
    }
}
