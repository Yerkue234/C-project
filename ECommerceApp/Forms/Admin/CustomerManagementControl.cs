using ECommerceApp.Data;
using ECommerceApp.Services;

namespace ECommerceApp.Forms.Admin;

public class CustomerManagementControl : UserControl
{
    private readonly AppDbContext _db;
    private readonly OrderService _orderSvc;
    private readonly Repositories.CustomerRepository _repo;
    private DataGridView _grid = null!;

    public CustomerManagementControl(AppDbContext db)
    {
        _db = db;
        _orderSvc = new OrderService(db);
        _repo = new Repositories.CustomerRepository(db);
        InitializeUI();
        LoadGrid();
    }

    private void InitializeUI()
    {
        BackColor = Color.Transparent;
        Controls.Add(new Label { Text = "👥 Customer Management", Font = new Font("Segoe UI", 20, FontStyle.Bold), ForeColor = Color.FromArgb(30, 30, 70), AutoSize = true, Location = new Point(0, 0) });

        _grid = new DataGridView
        {
            Location = new Point(0, 60), Size = new Size(1050, 580),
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
        _grid.Columns.Add("Id", "ID");       _grid.Columns["Id"].FillWeight = 6;
        _grid.Columns.Add("Name", "Full Name"); _grid.Columns["Name"].FillWeight = 25;
        _grid.Columns.Add("Email", "Email");    _grid.Columns["Email"].FillWeight = 28;
        _grid.Columns.Add("Phone", "Phone");    _grid.Columns["Phone"].FillWeight = 16;
        _grid.Columns.Add("Orders", "# Orders");_grid.Columns["Orders"].FillWeight = 10;
        _grid.Columns.Add("Address", "Address");_grid.Columns["Address"].FillWeight = 35;
        var viewBtnCol = new DataGridViewButtonColumn { Name = "ViewOrders", HeaderText = "Orders", Text = "📋 View Orders", UseColumnTextForButtonValue = true, FillWeight = 16 };
        _grid.Columns.Add(viewBtnCol);
        _grid.CellContentClick += Grid_CellClick;
        Controls.Add(_grid);
    }

    private void LoadGrid()
    {
        _grid.Rows.Clear();
        foreach (var c in _repo.GetAll())
            _grid.Rows.Add(c.Id, c.FullName, c.Email, c.Phone, c.Orders.Count, c.Address);
    }

    private void Grid_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        if (e.ColumnIndex == _grid.Columns["ViewOrders"].Index)
        {
            int customerId = (int)_grid.Rows[e.RowIndex].Cells["Id"].Value;
            string name = _grid.Rows[e.RowIndex].Cells["Name"].Value?.ToString() ?? "";
            var orders = _orderSvc.GetByCustomer(customerId);

            var dlg = new Form
            {
                Text = $"Orders for {name}", Size = new Size(700, 440),
                StartPosition = FormStartPosition.CenterParent, BackColor = Color.White
            };
            var g = new DataGridView
            {
                Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                RowHeadersVisible = false, Font = new Font("Segoe UI", 10),
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowTemplate = { Height = 38 }
            };
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 30, 70);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            g.ColumnHeadersHeight = 40;
            g.Columns.Add("Id", "Order #"); g.Columns.Add("Date", "Date"); g.Columns.Add("Items", "Items"); g.Columns.Add("Total", "Total"); g.Columns.Add("Status", "Status");
            foreach (var o in orders)
                g.Rows.Add(o.Id, o.OrderDate.ToString("dd MMM yyyy"), o.OrderItems.Count, $"${o.TotalAmount:F2}", o.Status);
            dlg.Controls.Add(g);
            dlg.ShowDialog();
        }
    }
}
