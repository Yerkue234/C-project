using ECommerceApp.Data;
using ECommerceApp.Models;
using ECommerceApp.Services;

namespace ECommerceApp.Forms.Customer;

public class ShopForm : Form
{
    private readonly AppDbContext _db;
    private readonly AppUser? _user;
    private readonly ProductService _productSvc;
    private readonly CartService _cart;

    private FlowLayoutPanel _productPanel = null!;
    private Panel _header = null!;
    private TextBox _txtSearch = null!;
    private ComboBox _cmbCat = null!;
    private Button _btnCart = null!;
    private Label _lblCartCount = null!;

    public ShopForm(AppDbContext db, AppUser? user)
    {
        _db = db;
        _user = user;
        _productSvc = new ProductService(db);
        _cart = new CartService();
        InitializeComponent();
        LoadProducts();
    }

    private void InitializeComponent()
    {
        Text = "ShopEase — Browse Products";
        Size = new Size(1200, 820);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(245, 246, 250);
        MinimumSize = new Size(900, 620);

        // Header bar
        _header = new Panel { Dock = DockStyle.Top, Height = 72, BackColor = Color.FromArgb(30, 30, 70) };

        var lblLogo = new Label
        {
            Text = "🛒 ShopEase",
            Font = new Font("Segoe UI", 18, FontStyle.Bold),
            ForeColor = Color.White,
            Bounds = new Rectangle(20, 18, 210, 38)
        };

        _txtSearch = new TextBox
        {
            Bounds = new Rectangle(240, 20, 380, 32),
            Font = new Font("Segoe UI", 12),
            PlaceholderText = "🔍 Search products..."
        };
        _txtSearch.TextChanged += (s, e) => LoadProducts();

        _cmbCat = new ComboBox
        {
            Bounds = new Rectangle(635, 22, 200, 32),
            Font = new Font("Segoe UI", 11),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        _cmbCat.Items.Add("All Categories");
        foreach (var c in _productSvc.GetCategories()) _cmbCat.Items.Add(c);
        _cmbCat.DisplayMember = "Name";
        _cmbCat.SelectedIndex = 0;
        _cmbCat.SelectedIndexChanged += (s, e) => LoadProducts();

        _btnCart = new Button
        {
            Text = "🛒 Cart (0)",
            Bounds = new Rectangle(1030, 18, 140, 36),
            BackColor = Color.FromArgb(99, 102, 241),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        _btnCart.FlatAppearance.BorderSize = 0;
        _btnCart.Click += BtnCart_Click;

        var lblUser = new Label
        {
            Text = _user != null ? $"👤 {_user.FullName}" : "👤 Guest",
            Font = new Font("Segoe UI", 10),
            ForeColor = Color.FromArgb(180, 180, 255),
            Bounds = new Rectangle(855, 26, 165, 24),
            TextAlign = ContentAlignment.MiddleCenter
        };

        _header.Controls.AddRange(new Control[] { lblLogo, _txtSearch, _cmbCat, lblUser, _btnCart });
        Controls.Add(_header);

        // Scrollable product grid
        _productPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = Color.FromArgb(242, 243, 250),
            Padding = new Padding(16)
        };
        Controls.Add(_productPanel);
    }

    private void LoadProducts()
    {
        _productPanel.Controls.Clear();
        var search = _txtSearch.Text.Trim();
        List<Product> products;
        if (!string.IsNullOrEmpty(search))
            products = _productSvc.Search(search);
        else if (_cmbCat.SelectedIndex > 0 && _cmbCat.SelectedItem is Category cat)
            products = _productSvc.GetByCategory(cat.Id);
        else
            products = _productSvc.GetAll();

        foreach (var p in products)
            _productPanel.Controls.Add(CreateProductCard(p));

        if (products.Count == 0)
        {
            _productPanel.Controls.Add(new Label
            {
                Text = "No products found.",
                Font = new Font("Segoe UI", 14),
                ForeColor = Color.Gray,
                AutoSize = true,
                Margin = new Padding(40)
            });
        }
    }

    private Panel CreateProductCard(Product product)
    {
        var card = new Panel
        {
            Size = new Size(240, 310),
            BackColor = Color.White,
            Margin = new Padding(12),
            Cursor = Cursors.Default
        };

        // Color accent bar (top)
        var accent = new Panel { Bounds = new Rectangle(0, 0, 240, 5), BackColor = Color.FromArgb(99, 102, 241) };

        // Product image area
        var imgPanel = new Panel { Bounds = new Rectangle(0, 5, 240, 130), BackColor = Color.FromArgb(240, 241, 248) };
        var lblEmoji = new Label
        {
            Text = GetCategoryEmoji(product.Category?.Name ?? ""),
            Font = new Font("Segoe UI", 36),
            Bounds = new Rectangle(0, 20, 240, 80),
            TextAlign = ContentAlignment.MiddleCenter
        };
        imgPanel.Controls.Add(lblEmoji);

        // Try to show actual image if path is set
        if (!string.IsNullOrEmpty(product.ImagePath) && File.Exists(product.ImagePath))
        {
            try
            {
                var pic = new PictureBox
                {
                    Bounds = new Rectangle(0, 5, 240, 130),
                    Image = Image.FromFile(product.ImagePath),
                    SizeMode = PictureBoxSizeMode.Zoom
                };
                card.Controls.Add(pic);
            }
            catch { }
        }

        var lblCat = new Label
        {
            Text = product.Category?.Name ?? "",
            Font = new Font("Segoe UI", 8),
            ForeColor = Color.FromArgb(99, 102, 241),
            Bounds = new Rectangle(12, 142, 216, 18),
            TextAlign = ContentAlignment.MiddleLeft
        };

        var lblName = new Label
        {
            Text = product.Name,
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 30, 70),
            Bounds = new Rectangle(12, 160, 216, 42),
            TextAlign = ContentAlignment.TopLeft
        };

        var lblPrice = new Label
        {
            Text = $"${product.Price:F2}",
            Font = new Font("Segoe UI", 15, FontStyle.Bold),
            ForeColor = Color.FromArgb(16, 185, 129),
            Bounds = new Rectangle(12, 207, 140, 30)
        };

        var lblStock = new Label
        {
            Text = product.Stock > 0 ? $"In stock: {product.Stock}" : "Out of stock",
            Font = new Font("Segoe UI", 8),
            ForeColor = product.Stock > 0 ? Color.Gray : Color.Red,
            Bounds = new Rectangle(12, 238, 140, 18)
        };

        var btnAdd = new Button
        {
            Text = "Add to Cart",
            Bounds = new Rectangle(12, 262, 216, 34),
            BackColor = product.Stock > 0 ? Color.FromArgb(99, 102, 241) : Color.LightGray,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            Cursor = product.Stock > 0 ? Cursors.Hand : Cursors.Default,
            Enabled = product.Stock > 0
        };
        btnAdd.FlatAppearance.BorderSize = 0;
        var capturedProduct = product;
        btnAdd.Click += (s, e) =>
        {
            _cart.AddItem(capturedProduct);
            _btnCart.Text = $"🛒 Cart ({_cart.ItemCount})";
            MessageBox.Show($"\"{capturedProduct.Name}\" added to cart!", "Added", MessageBoxButtons.OK, MessageBoxIcon.Information);
        };

        card.Controls.AddRange(new Control[] { accent, imgPanel, lblCat, lblName, lblPrice, lblStock, btnAdd });
        return card;
    }

    private static string GetCategoryEmoji(string category) => category switch
    {
        "Electronics" => "💻",
        "Clothing"    => "👕",
        "Books"       => "📚",
        "Home & Garden" => "🪴",
        "Sports"      => "⚽",
        _ => "🛍️"
    };

    private void BtnCart_Click(object? sender, EventArgs e)
    {
        if (_cart.ItemCount == 0) { MessageBox.Show("Your cart is empty!", "Cart", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
        using var cartForm = new CartForm(_cart, _db, _user);
        cartForm.ShowDialog();
        _btnCart.Text = $"🛒 Cart ({_cart.ItemCount})";
    }
}
