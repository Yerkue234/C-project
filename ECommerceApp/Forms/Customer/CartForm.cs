using ECommerceApp.Data;
using ECommerceApp.Models;
using ECommerceApp.Services;

namespace ECommerceApp.Forms.Customer;

public class CartForm : Form
{
    private readonly CartService _cart;
    private readonly AppDbContext _db;
    private readonly AppUser? _user;
    private DataGridView _grid = null!;
    private Label _lblTotal = null!;

    public CartForm(CartService cart, AppDbContext db, AppUser? user)
    {
        _cart = cart;
        _db = db;
        _user = user;
        InitializeComponent();
        LoadGrid();
    }

    private void InitializeComponent()
    {
        Text = "🛒 Your Shopping Cart";
        Size = new Size(800, 540);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.White;

        Controls.Add(new Label { Text = "Shopping Cart", Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = Color.FromArgb(30, 30, 70), AutoSize = true, Location = new Point(20, 20) });

        _grid = new DataGridView
        {
            Location = new Point(20, 70), Size = new Size(750, 320),
            ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
            BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
            RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            Font = new Font("Segoe UI", 11), AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            RowTemplate = { Height = 44 }, GridColor = Color.FromArgb(230, 230, 245)
        };
        _grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 30, 70);
        _grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        _grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        _grid.ColumnHeadersHeight = 44;
        _grid.Columns.Add("ProductId", "ID"); _grid.Columns["ProductId"].Visible = false;
        _grid.Columns.Add("Name", "Product");      _grid.Columns["Name"].FillWeight = 40;
        _grid.Columns.Add("Qty", "Qty");           _grid.Columns["Qty"].FillWeight = 10;
        _grid.Columns.Add("Price", "Unit Price");  _grid.Columns["Price"].FillWeight = 20;
        _grid.Columns.Add("Sub", "Subtotal");      _grid.Columns["Sub"].FillWeight = 20;
        var removeCol = new DataGridViewButtonColumn { Name = "Remove", HeaderText = "", Text = "🗑️ Remove", UseColumnTextForButtonValue = true, FillWeight = 15 };
        _grid.Columns.Add(removeCol);
        _grid.CellContentClick += Grid_CellClick;
        Controls.Add(_grid);

        _lblTotal = new Label
        {
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 30, 70),
            Location = new Point(20, 405),
            AutoSize = true
        };
        Controls.Add(_lblTotal);

        var btnCheckout = new Button
        {
            Text = "Proceed to Checkout →",
            Bounds = new Rectangle(520, 450, 250, 44),
            BackColor = Color.FromArgb(16, 185, 129),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 12, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btnCheckout.FlatAppearance.BorderSize = 0;
        btnCheckout.Click += BtnCheckout_Click;
        Controls.Add(btnCheckout);

        var btnContinue = new Button
        {
            Text = "← Continue Shopping",
            Bounds = new Rectangle(20, 450, 230, 44),
            BackColor = Color.FromArgb(245, 246, 250),
            ForeColor = Color.FromArgb(30, 30, 70),
            Font = new Font("Segoe UI", 12),
            FlatStyle = FlatStyle.Flat
        };
        btnContinue.Click += (s, e) => Close();
        Controls.Add(btnContinue);
    }

    private void LoadGrid()
    {
        _grid.Rows.Clear();
        foreach (var item in _cart.Items)
            _grid.Rows.Add(item.Product.Id, item.Product.Name, item.Quantity, $"${item.UnitPrice:F2}", $"${item.Subtotal:F2}");
        _lblTotal.Text = $"Total: ${_cart.Total:F2}";
    }

    private void Grid_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        if (e.ColumnIndex == _grid.Columns["Remove"].Index)
        {
            int id = (int)_grid.Rows[e.RowIndex].Cells["ProductId"].Value;
            _cart.RemoveItem(id);
            LoadGrid();
            if (_cart.ItemCount == 0) Close();
        }
    }

    private void BtnCheckout_Click(object? sender, EventArgs e)
    {
        using var checkout = new CheckoutForm(_cart, _db, _user);
        if (checkout.ShowDialog() == DialogResult.OK)
        {
            MessageBox.Show("🎉 Order placed successfully! Thank you for shopping with us.", "Order Confirmed", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }
    }
}
