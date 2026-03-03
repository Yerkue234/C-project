using ECommerceApp.Data;
using ECommerceApp.Models;
using ECommerceApp.Services;

namespace ECommerceApp.Forms.Admin;

public class ProductManagementControl : UserControl
{
    private readonly AppDbContext _db;
    private readonly ProductService _svc;
    private DataGridView _grid = null!;
    private TextBox _txtSearch = null!;
    private ComboBox _cmbCategory = null!;

    public ProductManagementControl(AppDbContext db)
    {
        _db = db;
        _svc = new ProductService(db);
        InitializeUI();
        LoadGrid();
    }

    private void InitializeUI()
    {
        BackColor = Color.Transparent;
        var header = MakeHeader("📦 Product Management");
        Controls.Add(header);

        // Toolbar
        var toolbar = new Panel { Location = new Point(0, 60), Size = new Size(1000, 46), BackColor = Color.Transparent };

        _txtSearch = new TextBox { Bounds = new Rectangle(0, 8, 220, 30), Font = new Font("Segoe UI", 11), PlaceholderText = "🔍 Search products..." };
        _txtSearch.TextChanged += (s, e) => LoadGrid();

        _cmbCategory = new ComboBox { Bounds = new Rectangle(230, 8, 170, 30), Font = new Font("Segoe UI", 11), DropDownStyle = ComboBoxStyle.DropDownList };
        _cmbCategory.Items.Add("All Categories");
        foreach (var c in _svc.GetCategories()) _cmbCategory.Items.Add(c);
        _cmbCategory.DisplayMember = "Name";
        _cmbCategory.SelectedIndex = 0;
        _cmbCategory.SelectedIndexChanged += (s, e) => LoadGrid();

        var btnAdd = MakeButton("➕ Add Product", Color.FromArgb(99, 102, 241));
        btnAdd.Location = new Point(840, 5);
        btnAdd.Click += BtnAdd_Click;

        toolbar.Controls.AddRange(new Control[] { _txtSearch, _cmbCategory, btnAdd });
        Controls.Add(toolbar);

        _grid = CreateGrid();
        _grid.Location = new Point(0, 115);
        _grid.Size = new Size(1050, 540);
        _grid.CellContentClick += Grid_CellClick;
        Controls.Add(_grid);
    }

    private void LoadGrid()
    {
        var search = _txtSearch.Text.Trim();
        List<Product> products;
        if (!string.IsNullOrEmpty(search))
            products = _svc.Search(search);
        else if (_cmbCategory.SelectedIndex > 0 && _cmbCategory.SelectedItem is Category cat)
            products = _svc.GetByCategory(cat.Id);
        else
            products = _svc.GetAll();

        _grid.Rows.Clear();
        foreach (var p in products)
            _grid.Rows.Add(p.Id, p.Name, p.Category?.Name ?? "—", $"${p.Price:F2}", p.Stock, "✏️ Edit", "🗑️ Delete");
    }

    private DataGridView CreateGrid()
    {
        var g = new DataGridView
        {
            ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
            BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
            RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            Font = new Font("Segoe UI", 10), AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            GridColor = Color.FromArgb(230, 230, 245), RowTemplate = { Height = 40 }
        };
        StyleGrid(g);
        g.Columns.Add("Id", "ID");           g.Columns["Id"].FillWeight = 5;
        g.Columns.Add("Name", "Product Name");g.Columns["Name"].FillWeight = 28;
        g.Columns.Add("Category", "Category");g.Columns["Category"].FillWeight = 16;
        g.Columns.Add("Price", "Price");      g.Columns["Price"].FillWeight = 13;
        g.Columns.Add("Stock", "Stock");      g.Columns["Stock"].FillWeight = 10;
        var editCol = new DataGridViewButtonColumn { Name = "Edit", HeaderText = "", Text = "✏️ Edit", UseColumnTextForButtonValue = true, FillWeight = 13 };
        var delCol  = new DataGridViewButtonColumn { Name = "Delete", HeaderText = "", Text = "🗑️ Delete", UseColumnTextForButtonValue = true, FillWeight = 13 };
        g.Columns.AddRange(editCol, delCol);
        return g;
    }

    private void Grid_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        int id = (int)_grid.Rows[e.RowIndex].Cells["Id"].Value;
        if (e.ColumnIndex == _grid.Columns["Edit"].Index)
        {
            var p = _svc.GetById(id);
            if (p == null) return;
            using var dlg = new ProductEditDialog(_svc, p);
            if (dlg.ShowDialog() == DialogResult.OK) LoadGrid();
        }
        else if (e.ColumnIndex == _grid.Columns["Delete"].Index)
        {
            if (MessageBox.Show("Delete this product?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            { _svc.DeleteProduct(id); LoadGrid(); }
        }
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        using var dlg = new ProductEditDialog(_svc, null);
        if (dlg.ShowDialog() == DialogResult.OK) LoadGrid();
    }

    static Label MakeHeader(string text) => new Label
    {
        Text = text, Font = new Font("Segoe UI", 20, FontStyle.Bold),
        ForeColor = Color.FromArgb(30, 30, 70), AutoSize = true, Location = new Point(0, 0)
    };
    static Button MakeButton(string text, Color color) => new Button
    {
        Text = text, Size = new Size(160, 36),
        BackColor = color, ForeColor = Color.White, Font = new Font("Segoe UI", 10, FontStyle.Bold),
        FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
    };
    static void StyleGrid(DataGridView g)
    {
        g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 30, 70);
        g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        g.ColumnHeadersHeight = 44;
        g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 248, 255);
    }
}

// ─── Product Edit Dialog ────────────────────────────────────────────────────
public class ProductEditDialog : Form
{
    private readonly ProductService _svc;
    private readonly Product? _existing;

    private TextBox _txtName = null!;
    private TextBox _txtDesc = null!;
    private TextBox _txtPrice = null!;
    private TextBox _txtStock = null!;
    private ComboBox _cmbCat = null!;
    private TextBox _txtImage = null!;

    public ProductEditDialog(ProductService svc, Product? product)
    {
        _svc = svc;
        _existing = product;
        InitUI();
    }

    private void InitUI()
    {
        Text = _existing == null ? "Add Product" : "Edit Product";
        Size = new Size(480, 460);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        BackColor = Color.White;

        var fields = new (string Label, Control Ctrl)[]
        {
            ("Product Name",  _txtName  = new TextBox { Font = new Font("Segoe UI", 11), Text = _existing?.Name ?? "" }),
            ("Description",   _txtDesc  = new TextBox { Font = new Font("Segoe UI", 11), Text = _existing?.Description ?? "" }),
            ("Price ($)",     _txtPrice = new TextBox { Font = new Font("Segoe UI", 11), Text = _existing?.Price.ToString() ?? "0.00" }),
            ("Stock",         _txtStock = new TextBox { Font = new Font("Segoe UI", 11), Text = _existing?.Stock.ToString() ?? "0" }),
            ("Image Path",    _txtImage = new TextBox { Font = new Font("Segoe UI", 11), Text = _existing?.ImagePath ?? "" }),
        };

        int y = 20;
        foreach (var (lbl, ctrl) in fields)
        {
            Controls.Add(new Label { Text = lbl, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.FromArgb(70, 70, 90), Bounds = new Rectangle(20, y, 420, 22) });
            ctrl.Bounds = new Rectangle(20, y + 24, 420, 32);
            Controls.Add(ctrl);
            y += 70;
        }

        // Category dropdown
        Controls.Add(new Label { Text = "Category", Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.FromArgb(70, 70, 90), Bounds = new Rectangle(20, y, 420, 22) });
        _cmbCat = new ComboBox { Bounds = new Rectangle(20, y + 24, 420, 32), Font = new Font("Segoe UI", 11), DropDownStyle = ComboBoxStyle.DropDownList };
        foreach (var c in _svc.GetCategories()) _cmbCat.Items.Add(c);
        _cmbCat.DisplayMember = "Name";
        _cmbCat.SelectedItem = _svc.GetCategories().FirstOrDefault(c => c.Id == _existing?.CategoryId);
        Controls.Add(_cmbCat);
        y += 70;

        var btnSave = new Button
        {
            Text = "Save", Bounds = new Rectangle(20, y + 10, 200, 40),
            BackColor = Color.FromArgb(99, 102, 241), ForeColor = Color.White,
            Font = new Font("Segoe UI", 12, FontStyle.Bold), FlatStyle = FlatStyle.Flat
        };
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.Click += Save;
        Controls.Add(btnSave);

        var btnCancel = new Button
        {
            Text = "Cancel", Bounds = new Rectangle(240, y + 10, 200, 40),
            FlatStyle = FlatStyle.Flat
        };
        btnCancel.Click += (s, e) => DialogResult = DialogResult.Cancel;
        Controls.Add(btnCancel);
    }

    private void Save(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_txtName.Text)) { MessageBox.Show("Name is required."); return; }
        if (!decimal.TryParse(_txtPrice.Text, out var price)) { MessageBox.Show("Invalid price."); return; }
        if (!int.TryParse(_txtStock.Text, out var stock)) { MessageBox.Show("Invalid stock."); return; }
        if (_cmbCat.SelectedItem is not Category cat) { MessageBox.Show("Select a category."); return; }

        if (_existing == null)
        {
            _svc.AddProduct(new Product { Name = _txtName.Text, Description = _txtDesc.Text, Price = price, Stock = stock, CategoryId = cat.Id, ImagePath = _txtImage.Text });
        }
        else
        {
            _existing.Name = _txtName.Text; _existing.Description = _txtDesc.Text;
            _existing.Price = price; _existing.Stock = stock;
            _existing.CategoryId = cat.Id; _existing.ImagePath = _txtImage.Text;
            _svc.UpdateProduct(_existing);
        }
        DialogResult = DialogResult.OK;
    }
}
