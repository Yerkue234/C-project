using ECommerceApp.Data;
using ECommerceApp.Models;
using ECommerceApp.Services;

namespace ECommerceApp.Forms.Admin;

public class OrderManagementControl : UserControl
{
    private readonly AppDbContext _db;
    private readonly OrderService _svc;
    private DataGridView _grid = null!;
    private ComboBox _cmbStatus = null!;

    public OrderManagementControl(AppDbContext db)
    {
        _db = db;
        _svc = new OrderService(db);
        InitializeUI();
        LoadGrid();
    }

    private void InitializeUI()
    {
        BackColor = Color.Transparent;
        Controls.Add(new Label { Text = "📋 Order Management", Font = new Font("Segoe UI", 20, FontStyle.Bold), ForeColor = Color.FromArgb(30, 30, 70), AutoSize = true, Location = new Point(0, 0) });

        Controls.Add(new Label { Text = "Filter by Status:", Location = new Point(0, 72), AutoSize = true, Font = new Font("Segoe UI", 10) });
        _cmbStatus = new ComboBox { Location = new Point(120, 68), Size = new Size(180, 30), Font = new Font("Segoe UI", 11), DropDownStyle = ComboBoxStyle.DropDownList };
        _cmbStatus.Items.Add("All");
        foreach (OrderStatus s in Enum.GetValues<OrderStatus>()) _cmbStatus.Items.Add(s);
        _cmbStatus.SelectedIndex = 0;
        _cmbStatus.SelectedIndexChanged += (s, e) => LoadGrid();
        Controls.Add(_cmbStatus);

        _grid = new DataGridView
        {
            Location = new Point(0, 115), Size = new Size(1050, 540),
            ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
            BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
            RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            Font = new Font("Segoe UI", 10), AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            RowTemplate = { Height = 40 }, GridColor = Color.FromArgb(230, 230, 245)
        };
        _grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 30, 70);
        _grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        _grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        _grid.ColumnHeadersHeight = 44;

        _grid.Columns.Add("Id", "Order #"); _grid.Columns["Id"].FillWeight = 8;
        _grid.Columns.Add("Customer", "Customer"); _grid.Columns["Customer"].FillWeight = 22;
        _grid.Columns.Add("Date", "Date"); _grid.Columns["Date"].FillWeight = 16;
        _grid.Columns.Add("Items", "Items"); _grid.Columns["Items"].FillWeight = 8;
        _grid.Columns.Add("Total", "Total"); _grid.Columns["Total"].FillWeight = 14;
        _grid.Columns.Add("Status", "Status"); _grid.Columns["Status"].FillWeight = 16;
        _grid.Columns.Add("Address", "Shipping Address"); _grid.Columns["Address"].FillWeight = 30;
        var updateCol = new DataGridViewButtonColumn { Name = "Update", HeaderText = "Action", Text = "Change Status", UseColumnTextForButtonValue = true, FillWeight = 18 };
        _grid.Columns.Add(updateCol);
        _grid.CellContentClick += Grid_CellClick;
        _grid.CellFormatting += Grid_CellFormatting;
        Controls.Add(_grid);
    }

    private void LoadGrid()
    {
        _grid.Rows.Clear();
        var orders = _svc.GetAllOrders();
        if (_cmbStatus.SelectedIndex > 0 && _cmbStatus.SelectedItem is OrderStatus st)
            orders = orders.Where(o => o.Status == st).ToList();

        foreach (var o in orders)
            _grid.Rows.Add(o.Id, o.Customer?.FullName ?? "—", o.OrderDate.ToString("dd MMM yyyy"), o.OrderItems.Count, $"${o.TotalAmount:F2}", o.Status.ToString(), o.ShippingAddress);
    }

    private void Grid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (_grid.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
        {
            var status = e.Value.ToString();
            e.CellStyle.ForeColor = status switch
            {
                "Pending"    => Color.FromArgb(245, 158, 11),
                "Processing" => Color.FromArgb(99, 102, 241),
                "Shipped"    => Color.FromArgb(59, 130, 246),
                "Delivered"  => Color.FromArgb(16, 185, 129),
                "Cancelled"  => Color.FromArgb(239, 68, 68),
                _ => Color.Black
            };
            e.CellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        }
    }

    private void Grid_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        if (e.ColumnIndex == _grid.Columns["Update"].Index)
        {
            int id = (int)_grid.Rows[e.RowIndex].Cells["Id"].Value;
            using var dlg = new StatusDialog();
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                _svc.UpdateStatus(id, dlg.SelectedStatus);
                LoadGrid();
            }
        }
    }
}

public class StatusDialog : Form
{
    public OrderStatus SelectedStatus { get; private set; }
    private ComboBox _cmb = null!;

    public StatusDialog()
    {
        Text = "Update Order Status"; Size = new Size(320, 180);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog; MaximizeBox = false; BackColor = Color.White;

        Controls.Add(new Label { Text = "New Status:", Bounds = new Rectangle(20, 25, 120, 24), Font = new Font("Segoe UI", 10, FontStyle.Bold) });
        _cmb = new ComboBox { Bounds = new Rectangle(20, 52, 270, 32), Font = new Font("Segoe UI", 11), DropDownStyle = ComboBoxStyle.DropDownList };
        foreach (OrderStatus s in Enum.GetValues<OrderStatus>()) _cmb.Items.Add(s);
        _cmb.SelectedIndex = 0;
        Controls.Add(_cmb);

        var btnOk = new Button { Text = "Update", Bounds = new Rectangle(20, 105, 125, 36), BackColor = Color.FromArgb(99, 102, 241), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 11, FontStyle.Bold) };
        btnOk.FlatAppearance.BorderSize = 0;
        btnOk.Click += (s, e) => { SelectedStatus = (OrderStatus)_cmb.SelectedItem!; DialogResult = DialogResult.OK; };
        var btnCancel = new Button { Text = "Cancel", Bounds = new Rectangle(165, 105, 125, 36), FlatStyle = FlatStyle.Flat };
        btnCancel.Click += (s, e) => DialogResult = DialogResult.Cancel;
        Controls.AddRange(new Control[] { btnOk, btnCancel });
    }
}
