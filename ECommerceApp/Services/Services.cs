using ECommerceApp.Data;
using ECommerceApp.Models;

namespace ECommerceApp.Services;

public class AuthService
{
    private readonly AppDbContext _db;
    public static AppUser? CurrentUser { get; private set; }

    public AuthService(AppDbContext db) => _db = db;

    public AppUser? Login(string username, string password)
    {
        var user = _db.Users.FirstOrDefault(u => u.Username == username);
        if (user == null) return null;
        if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash)) return null;
        CurrentUser = user;
        return user;
    }

    public void Logout() => CurrentUser = null;
}

public class ProductService
{
    private readonly AppDbContext _db;
    private readonly Repositories.ProductRepository _repo;
    private readonly Repositories.CategoryRepository _catRepo;

    public ProductService(AppDbContext db)
    {
        _db = db;
        _repo = new Repositories.ProductRepository(db);
        _catRepo = new Repositories.CategoryRepository(db);
    }

    public List<Product> GetAll() => _repo.GetAll();
    public List<Product> GetByCategory(int catId) => _repo.GetByCategory(catId);
    public List<Product> Search(string keyword) => _repo.Search(keyword);
    public Product? GetById(int id) => _repo.GetById(id);
    public List<Category> GetCategories() => _catRepo.GetAll();

    public void AddProduct(Product p) => _repo.Add(p);
    public void UpdateProduct(Product p) => _repo.Update(p);
    public void DeleteProduct(int id) => _repo.Delete(id);

    public void AddCategory(Category c) => _catRepo.Add(c);
    public void UpdateCategory(Category c) => _catRepo.Update(c);
    public void DeleteCategory(int id) => _catRepo.Delete(id);
}

public class CartService
{
    private readonly List<CartItem> _items = new();

    public IReadOnlyList<CartItem> Items => _items.AsReadOnly();
    public decimal Total => _items.Sum(i => i.Subtotal);
    public int ItemCount => _items.Sum(i => i.Quantity);

    public void AddItem(Product product, int qty = 1)
    {
        var existing = _items.FirstOrDefault(i => i.Product.Id == product.Id);
        if (existing != null)
            existing.Quantity += qty;
        else
            _items.Add(new CartItem { Product = product, Quantity = qty, UnitPrice = product.Price });
    }

    public void RemoveItem(int productId) =>
        _items.RemoveAll(i => i.Product.Id == productId);

    public void UpdateQuantity(int productId, int qty)
    {
        var item = _items.FirstOrDefault(i => i.Product.Id == productId);
        if (item != null)
        {
            if (qty <= 0) _items.Remove(item);
            else item.Quantity = qty;
        }
    }

    public void Clear() => _items.Clear();
}

public class CartItem
{
    public Product Product { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Subtotal => UnitPrice * Quantity;
}

public class OrderService
{
    private readonly AppDbContext _db;
    private readonly Repositories.OrderRepository _repo;
    private readonly Repositories.CustomerRepository _custRepo;

    public OrderService(AppDbContext db)
    {
        _db = db;
        _repo = new Repositories.OrderRepository(db);
        _custRepo = new Repositories.CustomerRepository(db);
    }

    public List<Order> GetAllOrders() => _repo.GetAll();
    public List<Order> GetByCustomer(int customerId) => _repo.GetByCustomer(customerId);
    public Order? GetById(int id) => _repo.GetById(id);

    public Order PlaceOrder(CartService cart, Customer customer)
    {
        // Ensure customer exists
        var existing = _custRepo.GetByEmail(customer.Email);
        if (existing == null)
        {
            _custRepo.Add(customer);
            existing = customer;
        }

        var order = new Order
        {
            CustomerId = existing.Id,
            OrderDate = DateTime.Now,
            Status = OrderStatus.Pending,
            ShippingAddress = customer.Address,
            TotalAmount = cart.Total,
            OrderItems = cart.Items.Select(i => new OrderItem
            {
                ProductId = i.Product.Id,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice
            }).ToList()
        };

        _repo.Add(order);

        // Update stock
        foreach (var item in cart.Items)
        {
            var product = _db.Products.Find(item.Product.Id);
            if (product != null)
            {
                product.Stock -= item.Quantity;
                _db.Products.Update(product);
            }
        }
        _db.SaveChanges();

        return order;
    }

    public void UpdateStatus(int orderId, OrderStatus status)
    {
        var order = _repo.GetById(orderId);
        if (order != null)
        {
            order.Status = status;
            _repo.Update(order);
        }
    }

    // Dashboard stats
    public decimal GetTotalRevenue() => _db.Orders.Where(o => o.Status != OrderStatus.Cancelled).Sum(o => (decimal?)o.TotalAmount) ?? 0;
    public int GetTotalOrders() => _db.Orders.Count();
    public int GetTotalProducts() => _db.Products.Count();
    public int GetTotalCustomers() => _db.Customers.Count();
}
