using ECommerceApp.Data;
using ECommerceApp.Services;

namespace ECommerceApp.Forms.Admin;

public class DashboardForm : Form
{
    private readonly AppDbContext _db;
    private readonly OrderService _orderService;
    private Panel _sidebar = null!;
    private Panel _contentArea = null!;
    private Button? _activeBtn;

    public DashboardForm(AppDbContext db)
    {
        _db = db;
        _orderService = new OrderService(db);
        InitializeComponent();
        ShowHome();
    }

    private void InitializeComponent()
    {
        Text = "ShopEase Admin — Dashboard";
        Size = new Size(1280, 760);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(245, 246, 250);
        MinimumSize = new Size(1000, 600);

        // Sidebar
        _sidebar = new Panel
        {
            Dock = DockStyle.Left,
            Width = 230,
            BackColor = Color.FromArgb(30, 30, 70)
        };

        var logo = new Label
        {
            Text = "🛒 ShopEase",
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            ForeColor = Color.White,
            Bounds = new Rectangle(0, 20, 230, 45),
            TextAlign = ContentAlignment.MiddleCenter
        };
        var lblAdmin = new Label
        {
            Text = "Admin Panel",
            Font = new Font("Segoe UI", 9),
            ForeColor = Color.FromArgb(150, 150, 210),
            Bounds = new Rectangle(0, 60, 230, 22),
            TextAlign = ContentAlignment.MiddleCenter
        };
        var divider = new Panel { Bounds = new Rectangle(20, 90, 190, 1), BackColor = Color.FromArgb(60, 60, 100) };

        _sidebar.Controls.AddRange(new Control[] { logo, lblAdmin, divider });

        string[] navItems = { "🏠  Dashboard", "📦  Products", "🏷️  Categories", "📋  Orders", "👥  Customers" };
        Action[] navActions = { ShowHome, ShowProducts, ShowCategories, ShowOrders, ShowCustomers };

        for (int i = 0; i < navItems.Length; i++)
        {
            int idx = i;
            var btn = new Button
            {
                Text = navItems[i],
                Bounds = new Rectangle(0, 110 + i * 52, 230, 48),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = Color.FromArgb(200, 200, 240),
                Font = new Font("Segoe UI", 11),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(20, 0, 0, 0),
                Cursor = Cursors.Hand,
                Tag = navItems[i]
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 50, 120);
            btn.Click += (s, e) => { SetActiveNav((Button)s!); navActions[idx](); };
            _sidebar.Controls.Add(btn);
            if (i == 0) { SetActiveNav(btn); }
        }

        // Logout button at bottom
        var btnLogout = new Button
        {
            Text = "🚪  Logout",
            Bounds = new Rectangle(0, 680, 230, 44),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.Transparent,
            ForeColor = Color.FromArgb(200, 100, 100),
            Font = new Font("Segoe UI", 11),
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(20, 0, 0, 0),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left
        };
        btnLogout.FlatAppearance.BorderSize = 0;
        btnLogout.Click += (s, e) => { Close(); };
        _sidebar.Controls.Add(btnLogout);

        // Content area
        _contentArea = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(245, 246, 250),
            Padding = new Padding(24)
        };

        Controls.Add(_contentArea);
        Controls.Add(_sidebar);
    }

    private void SetActiveNav(Button btn)
    {
        if (_activeBtn != null)
        {
            _activeBtn.BackColor = Color.Transparent;
            _activeBtn.ForeColor = Color.FromArgb(200, 200, 240);
        }
        btn.BackColor = Color.FromArgb(99, 102, 241);
        btn.ForeColor = Color.White;
        _activeBtn = btn;
    }

    private void LoadContent(Control control)
    {
        _contentArea.Controls.Clear();
        control.Dock = DockStyle.Fill;
        _contentArea.Controls.Add(control);
    }

    private void ShowHome()
    {
        var panel = new Panel { BackColor = Color.Transparent };

        var title = new Label
        {
            Text = "Dashboard Overview",
            Font = new Font("Segoe UI", 20, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 30, 70),
            AutoSize = true,
            Location = new Point(0, 0)
        };
        panel.Controls.Add(title);

        // Stat cards
        var stats = new[]
        {
            ("Total Products",  _orderService.GetTotalProducts().ToString(),  "📦", Color.FromArgb(99, 102, 241)),
            ("Total Orders",    _orderService.GetTotalOrders().ToString(),    "📋", Color.FromArgb(16, 185, 129)),
            ("Total Revenue",   $"${_orderService.GetTotalRevenue():F2}",     "💰", Color.FromArgb(245, 158, 11)),
            ("Total Customers", _orderService.GetTotalCustomers().ToString(), "👥", Color.FromArgb(239, 68, 68))
        };

        for (int i = 0; i < stats.Length; i++)
        {
            var (label, value, icon, color) = stats[i];
            var card = CreateStatCard(label, value, icon, color);
            card.Location = new Point(i * 280, 60);
            panel.Controls.Add(card);
        }

        // Recent orders table
        var lblRecent = new Label
        {
            Text = "Recent Orders",
            Font = new Font("Segoe UI", 14, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 30, 70),
            Location = new Point(0, 220),
            AutoSize = true
        };
        panel.Controls.Add(lblRecent);

        var grid = new DataGridView
        {
            Location = new Point(0, 255),
            Size = new Size(1000, 380),
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.None,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            Font = new Font("Segoe UI", 10),
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            GridColor = Color.FromArgb(230, 230, 245)
        };
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 30, 70);
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        grid.ColumnHeadersHeight = 40;
        grid.Columns.Add("Id", "Order #");
        grid.Columns.Add("Customer", "Customer");
        grid.Columns.Add("Date", "Date");
        grid.Columns.Add("Total", "Total");
        grid.Columns.Add("Status", "Status");

        var orders = _orderService.GetAllOrders().Take(10);
        foreach (var o in orders)
            grid.Rows.Add(o.Id, o.Customer?.FullName ?? "—", o.OrderDate.ToString("dd MMM yyyy"), $"${o.TotalAmount:F2}", o.Status);

        panel.Controls.Add(grid);
        LoadContent(panel);
    }

    private Panel CreateStatCard(string label, string value, string icon, Color color)
    {
        var card = new Panel
        {
            Size = new Size(255, 115),
            BackColor = Color.White,
            Cursor = Cursors.Default
        };

        var iconLbl = new Label
        {
            Text = icon,
            Font = new Font("Segoe UI", 24),
            ForeColor = color,
            Bounds = new Rectangle(16, 16, 50, 50)
        };
        var valueLbl = new Label
        {
            Text = value,
            Font = new Font("Segoe UI", 22, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 30, 70),
            Bounds = new Rectangle(75, 20, 165, 45)
        };
        var labelLbl = new Label
        {
            Text = label,
            Font = new Font("Segoe UI", 10),
            ForeColor = Color.Gray,
            Bounds = new Rectangle(16, 75, 220, 25)
        };

        // Color accent bar at top
        var accent = new Panel { Bounds = new Rectangle(0, 0, 255, 5), BackColor = color };

        card.Controls.AddRange(new Control[] { accent, iconLbl, valueLbl, labelLbl });
        return card;
    }

    private void ShowProducts() => LoadContent(new ProductManagementControl(_db));
    private void ShowCategories() => LoadContent(new CategoryManagementControl(_db));
    private void ShowOrders() => LoadContent(new OrderManagementControl(_db));
    private void ShowCustomers() => LoadContent(new CustomerManagementControl(_db));
}
