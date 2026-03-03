using ECommerceApp.Models;
using ECommerceApp.Data;
using Microsoft.EntityFrameworkCore;

namespace ECommerceApp.Repositories;

public class ProductRepository
{
    private readonly AppDbContext _db;
    public ProductRepository(AppDbContext db) => _db = db;

    public List<Product> GetAll() =>
        _db.Products.Include(p => p.Category).ToList();

    public List<Product> GetByCategory(int categoryId) =>
        _db.Products.Include(p => p.Category)
                    .Where(p => p.CategoryId == categoryId).ToList();

    public List<Product> Search(string keyword) =>
        _db.Products.Include(p => p.Category)
                    .Where(p => p.Name.Contains(keyword) || p.Description.Contains(keyword))
                    .ToList();

    public Product? GetById(int id) =>
        _db.Products.Include(p => p.Category).FirstOrDefault(p => p.Id == id);

    public void Add(Product product) { _db.Products.Add(product); _db.SaveChanges(); }

    public void Update(Product product) { _db.Products.Update(product); _db.SaveChanges(); }

    public void Delete(int id)
    {
        var p = _db.Products.Find(id);
        if (p != null) { _db.Products.Remove(p); _db.SaveChanges(); }
    }
}

public class CategoryRepository
{
    private readonly AppDbContext _db;
    public CategoryRepository(AppDbContext db) => _db = db;

    public List<Category> GetAll() => _db.Categories.ToList();
    public Category? GetById(int id) => _db.Categories.Find(id);
    public void Add(Category c) { _db.Categories.Add(c); _db.SaveChanges(); }
    public void Update(Category c) { _db.Categories.Update(c); _db.SaveChanges(); }
    public void Delete(int id)
    {
        var c = _db.Categories.Find(id);
        if (c != null) { _db.Categories.Remove(c); _db.SaveChanges(); }
    }
}

public class OrderRepository
{
    private readonly AppDbContext _db;
    public OrderRepository(AppDbContext db) => _db = db;

    public List<Order> GetAll() =>
        _db.Orders.Include(o => o.Customer)
                  .Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
                  .OrderByDescending(o => o.OrderDate).ToList();

    public List<Order> GetByCustomer(int customerId) =>
        _db.Orders.Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
                  .Where(o => o.CustomerId == customerId)
                  .OrderByDescending(o => o.OrderDate).ToList();

    public Order? GetById(int id) =>
        _db.Orders.Include(o => o.Customer)
                  .Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
                  .FirstOrDefault(o => o.Id == id);

    public void Add(Order order) { _db.Orders.Add(order); _db.SaveChanges(); }
    public void Update(Order order) { _db.Orders.Update(order); _db.SaveChanges(); }
}

public class CustomerRepository
{
    private readonly AppDbContext _db;
    public CustomerRepository(AppDbContext db) => _db = db;

    public List<Customer> GetAll() =>
        _db.Customers.Include(c => c.Orders).ToList();

    public Customer? GetById(int id) =>
        _db.Customers.Include(c => c.Orders).FirstOrDefault(c => c.Id == id);

    public Customer? GetByEmail(string email) =>
        _db.Customers.FirstOrDefault(c => c.Email == email);

    public void Add(Customer c) { _db.Customers.Add(c); _db.SaveChanges(); }
    public void Update(Customer c) { _db.Customers.Update(c); _db.SaveChanges(); }
}
