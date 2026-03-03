using ECommerceApp.Data;
using ECommerceApp.Models;
using ECommerceApp.Services;

namespace ECommerceApp.Forms.Admin;

public class CategoryManagementControl : UserControl
{
    private readonly ProductService _svc;
    private DataGridView _grid = null!;

    public CategoryManagementControl(AppDbContext db)
    {
        _svc = new ProductService(db);
        InitializeUI();
        LoadGrid();
    }

    private void InitializeUI()
    {
        BackColor = Color.Transparent;
        var header = new Label { Text = "🏷️ Category Management", Font = new Font("Segoe UI", 20, FontStyle.Bold), ForeColor = Color.FromArgb(30, 30, 70), AutoSize = true, Location = new Point(0, 0) };
        Controls.Add(header);

        var btnAdd = new Button
        {
            Text = "➕ Add Category", Size = new Size(160, 36), Location = new Point(840, 60),
            BackColor = Color.FromArgb(99, 102, 241), ForeColor = Color.White,
            Font = new Font("Segoe UI", 10, FontStyle.Bold), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
        };
        btnAdd.FlatAppearance.BorderSize = 0;
        btnAdd.Click += BtnAdd_Click;
        Controls.Add(btnAdd);

        _grid = new DataGridView
        {
            Location = new Point(0, 115), Size = new Size(700, 500),
            ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
            BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
            RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            Font = new Font("Segoe UI", 11), AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            RowTemplate = { Height = 44 }
        };
        _grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 30, 70);
        _grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        _grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        _grid.ColumnHeadersHeight = 44;
        _grid.Columns.Add("Id", "ID");           _grid.Columns["Id"].FillWeight = 8;
        _grid.Columns.Add("Name", "Name");       _grid.Columns["Name"].FillWeight = 30;
        _grid.Columns.Add("Desc", "Description");_grid.Columns["Desc"].FillWeight = 40;
        var editBtnCol = new DataGridViewButtonColumn { Name = "Edit", HeaderText = "", Text = "✏️ Edit", UseColumnTextForButtonValue = true, FillWeight = 12 };
        var delBtnCol  = new DataGridViewButtonColumn { Name = "Delete", HeaderText = "", Text = "🗑️ Delete", UseColumnTextForButtonValue = true, FillWeight = 12 };
        _grid.Columns.AddRange(editBtnCol, delBtnCol);
        _grid.CellContentClick += Grid_CellClick;
        Controls.Add(_grid);
    }

    private void LoadGrid()
    {
        _grid.Rows.Clear();
        foreach (var c in _svc.GetCategories())
            _grid.Rows.Add(c.Id, c.Name, c.Description);
    }

    private void Grid_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        int id = (int)_grid.Rows[e.RowIndex].Cells["Id"].Value;
        if (e.ColumnIndex == _grid.Columns["Edit"].Index)
        {
            string name = _grid.Rows[e.RowIndex].Cells["Name"].Value?.ToString() ?? "";
            string desc = _grid.Rows[e.RowIndex].Cells["Desc"].Value?.ToString() ?? "";
            using var dlg = new CategoryDialog(name, desc);
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                _svc.UpdateCategory(new Category { Id = id, Name = dlg.CategoryName, Description = dlg.CategoryDesc });
                LoadGrid();
            }
        }
        else if (e.ColumnIndex == _grid.Columns["Delete"].Index)
        {
            if (MessageBox.Show("Delete this category?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            { _svc.DeleteCategory(id); LoadGrid(); }
        }
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        using var dlg = new CategoryDialog("", "");
        if (dlg.ShowDialog() == DialogResult.OK)
        {
            _svc.AddCategory(new Category { Name = dlg.CategoryName, Description = dlg.CategoryDesc });
            LoadGrid();
        }
    }
}

public class CategoryDialog : Form
{
    public string CategoryName { get; private set; } = "";
    public string CategoryDesc { get; private set; } = "";
    private TextBox _txtName = null!, _txtDesc = null!;

    public CategoryDialog(string name, string desc)
    {
        Text = string.IsNullOrEmpty(name) ? "Add Category" : "Edit Category";
        Size = new Size(400, 260); StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; BackColor = Color.White;

        Controls.Add(new Label { Text = "Name", Font = new Font("Segoe UI", 10, FontStyle.Bold), Bounds = new Rectangle(20, 20, 340, 22) });
        _txtName = new TextBox { Text = name, Bounds = new Rectangle(20, 45, 340, 32), Font = new Font("Segoe UI", 11) };
        Controls.Add(_txtName);

        Controls.Add(new Label { Text = "Description", Font = new Font("Segoe UI", 10, FontStyle.Bold), Bounds = new Rectangle(20, 90, 340, 22) });
        _txtDesc = new TextBox { Text = desc, Bounds = new Rectangle(20, 115, 340, 32), Font = new Font("Segoe UI", 11) };
        Controls.Add(_txtDesc);

        var btnOk = new Button { Text = "Save", Bounds = new Rectangle(20, 170, 155, 40), BackColor = Color.FromArgb(99, 102, 241), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 11, FontStyle.Bold) };
        btnOk.FlatAppearance.BorderSize = 0;
        btnOk.Click += (s, e) =>
        {
            if (string.IsNullOrWhiteSpace(_txtName.Text)) { MessageBox.Show("Name required."); return; }
            CategoryName = _txtName.Text; CategoryDesc = _txtDesc.Text; DialogResult = DialogResult.OK;
        };
        var btnCancel = new Button { Text = "Cancel", Bounds = new Rectangle(205, 170, 155, 40), FlatStyle = FlatStyle.Flat };
        btnCancel.Click += (s, e) => DialogResult = DialogResult.Cancel;
        Controls.AddRange(new Control[] { _txtName, _txtDesc, btnOk, btnCancel });
    }
}
