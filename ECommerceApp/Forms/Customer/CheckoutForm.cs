using ECommerceApp.Data;
using ECommerceApp.Models;
using ECommerceApp.Services;

namespace ECommerceApp.Forms.Customer;

public class CheckoutForm : Form
{
    private readonly CartService _cart;
    private readonly AppDbContext _db;
    private readonly AppUser? _user;

    private TextBox _txtName = null!, _txtEmail = null!, _txtPhone = null!, _txtAddress = null!, _txtNotes = null!;

    public CheckoutForm(CartService cart, AppDbContext db, AppUser? user)
    {
        _cart = cart;
        _db = db;
        _user = user;
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        Text = "Checkout";
        Size = new Size(860, 620);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.White;

        // Left — customer info
        var leftPanel = new Panel { Bounds = new Rectangle(0, 0, 500, 620), BackColor = Color.White };
        leftPanel.Controls.Add(new Label { Text = "Shipping Information", Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.FromArgb(30, 30, 70), Bounds = new Rectangle(20, 20, 460, 36) });

        var fields = new (string Label, TextBox Box, bool isMulti)[]
        {
            ("Full Name *",    _txtName    = MakeTextBox(100), false),
            ("Email *",        _txtEmail   = MakeTextBox(162), false),
            ("Phone",          _txtPhone   = MakeTextBox(224), false),
            ("Shipping Address *", _txtAddress = MakeTextBox(286), false),
            ("Notes (optional)",   _txtNotes   = MakeTextBox(348), false),
        };

        int y = 66;
        foreach (var (label, box, _) in fields)
        {
            leftPanel.Controls.Add(new Label { Text = label, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.FromArgb(80, 80, 100), Bounds = new Rectangle(20, y, 460, 22) });
            box.Bounds = new Rectangle(20, y + 24, 460, 34);
            leftPanel.Controls.Add(box);
            y += 76;
        }

        // Pre-fill if user is logged in
        if (_user != null)
        {
            _txtName.Text = _user.FullName;
            _txtEmail.Text = _user.Email;
        }

        var btnPlace = new Button
        {
            Text = "✅ Place Order",
            Bounds = new Rectangle(20, y + 10, 460, 48),
            BackColor = Color.FromArgb(16, 185, 129),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
        };
        btnPlace.FlatAppearance.BorderSize = 0;
        btnPlace.Click += BtnPlace_Click;
        leftPanel.Controls.Add(btnPlace);

        // Right — order summary
        var rightPanel = new Panel { Bounds = new Rectangle(500, 0, 360, 620), BackColor = Color.FromArgb(248, 248, 255) };
        rightPanel.Controls.Add(new Label { Text = "Order Summary", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.FromArgb(30, 30, 70), Bounds = new Rectangle(20, 20, 320, 30) });

        var divider = new Panel { Bounds = new Rectangle(20, 58, 320, 1), BackColor = Color.FromArgb(220, 220, 240) };
        rightPanel.Controls.Add(divider);

        int ry = 70;
        foreach (var item in _cart.Items)
        {
            rightPanel.Controls.Add(new Label { Text = item.Product.Name, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.FromArgb(40, 40, 70), Bounds = new Rectangle(20, ry, 220, 22) });
            rightPanel.Controls.Add(new Label { Text = $"x{item.Quantity}  ${item.Subtotal:F2}", Font = new Font("Segoe UI", 10), ForeColor = Color.Gray, Bounds = new Rectangle(20, ry + 22, 320, 20) });
            ry += 52;
        }

        var totalDiv = new Panel { Bounds = new Rectangle(20, ry + 6, 320, 1), BackColor = Color.FromArgb(200, 200, 220) };
        rightPanel.Controls.Add(totalDiv);
        rightPanel.Controls.Add(new Label { Text = $"Total: ${_cart.Total:F2}", Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.FromArgb(16, 185, 129), Bounds = new Rectangle(20, ry + 14, 320, 34) });
        rightPanel.Controls.Add(new Label { Text = "Items: " + _cart.ItemCount, Font = new Font("Segoe UI", 10), ForeColor = Color.Gray, Bounds = new Rectangle(20, ry + 52, 200, 22) });

        Controls.AddRange(new Control[] { leftPanel, rightPanel });
    }

    private static TextBox MakeTextBox(int _ /* unused, bound set after */) => new TextBox { Font = new Font("Segoe UI", 11) };

    private void BtnPlace_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_txtName.Text)) { MessageBox.Show("Full name is required."); return; }
        if (string.IsNullOrWhiteSpace(_txtEmail.Text)) { MessageBox.Show("Email is required."); return; }
        if (string.IsNullOrWhiteSpace(_txtAddress.Text)) { MessageBox.Show("Shipping address is required."); return; }

        var customer = new Models.Customer
        {
            FullName = _txtName.Text,
            Email = _txtEmail.Text,
            Phone = _txtPhone.Text,
            Address = _txtAddress.Text
        };

        var svc = new OrderService(_db);
        var order = svc.PlaceOrder(_cart, customer);
        _cart.Clear();

        DialogResult = DialogResult.OK;
    }
}
