using ECommerceApp.Data;
using ECommerceApp.Services;

namespace ECommerceApp.Forms.Admin;

public class LoginForm : Form
{
    private readonly AppDbContext _db;
    private readonly AuthService _auth;

    // Controls
    private Panel _leftPanel = null!;
    private Panel _rightPanel = null!;
    private Label _lblTitle = null!;
    private Label _lblSubtitle = null!;
    private Label _lblUser = null!;
    private TextBox _txtUsername = null!;
    private Label _lblPass = null!;
    private TextBox _txtPassword = null!;
    private Button _btnLogin = null!;
    private Label _lblError = null!;
    private Label _lblShop = null!;
    private LinkLabel _lnkShop = null!;

    public LoginForm(AppDbContext db)
    {
        _db = db;
        _auth = new AuthService(db);
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        Text = "ECommerce — Sign In";
        Size = new Size(900, 560);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BackColor = Color.White;

        // Left decorative panel
        _leftPanel = new Panel
        {
            Dock = DockStyle.Left,
            Width = 420,
            BackColor = Color.FromArgb(30, 30, 70)
        };

        var lblBrand = new Label
        {
            Text = "🛒",
            Font = new Font("Segoe UI", 48),
            ForeColor = Color.White,
            TextAlign = ContentAlignment.MiddleCenter,
            Bounds = new Rectangle(0, 140, 420, 80)
        };
        var lblBrandName = new Label
        {
            Text = "ShopEase",
            Font = new Font("Segoe UI", 32, FontStyle.Bold),
            ForeColor = Color.White,
            TextAlign = ContentAlignment.MiddleCenter,
            Bounds = new Rectangle(0, 220, 420, 50)
        };
        var lblTagline = new Label
        {
            Text = "Your one-stop Windows shop",
            Font = new Font("Segoe UI", 13),
            ForeColor = Color.FromArgb(180, 180, 240),
            TextAlign = ContentAlignment.MiddleCenter,
            Bounds = new Rectangle(0, 275, 420, 30)
        };

        // Accent bar at bottom of left panel
        var accentBar = new Panel
        {
            Bounds = new Rectangle(0, 430, 420, 5),
            BackColor = Color.FromArgb(99, 102, 241)
        };
        _leftPanel.Controls.AddRange(new Control[] { lblBrand, lblBrandName, lblTagline, accentBar });

        // Right login panel
        _rightPanel = new Panel
        {
            Location = new Point(420, 0),
            Size = new Size(480, 560),
            BackColor = Color.White
        };

        _lblTitle = new Label
        {
            Text = "Welcome back",
            Font = new Font("Segoe UI", 22, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 30, 70),
            Bounds = new Rectangle(50, 80, 380, 45)
        };
        _lblSubtitle = new Label
        {
            Text = "Sign in to your account",
            Font = new Font("Segoe UI", 11),
            ForeColor = Color.Gray,
            Bounds = new Rectangle(50, 125, 380, 25)
        };

        _lblUser = MakeLabel("Username", 190);
        _txtUsername = MakeTextBox(215, false);
        _txtUsername.Text = "admin";

        _lblPass = MakeLabel("Password", 270);
        _txtPassword = MakeTextBox(295, true);
        _txtPassword.Text = "admin123";

        _btnLogin = new Button
        {
            Text = "Sign In",
            Bounds = new Rectangle(50, 365, 380, 48),
            BackColor = Color.FromArgb(99, 102, 241),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 13, FontStyle.Bold),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        _btnLogin.FlatAppearance.BorderSize = 0;
        _btnLogin.Click += BtnLogin_Click;

        _lblError = new Label
        {
            Text = "",
            Font = new Font("Segoe UI", 10),
            ForeColor = Color.Red,
            Bounds = new Rectangle(50, 340, 380, 22),
            TextAlign = ContentAlignment.MiddleCenter
        };

        var separator = new Label
        {
            Text = "─────────  or  ─────────",
            ForeColor = Color.LightGray,
            Font = new Font("Segoe UI", 9),
            Bounds = new Rectangle(50, 425, 380, 20),
            TextAlign = ContentAlignment.MiddleCenter
        };

        _lnkShop = new LinkLabel
        {
            Text = "Continue as Guest (Browse Shop)",
            Bounds = new Rectangle(50, 450, 380, 28),
            Font = new Font("Segoe UI", 11),
            TextAlign = ContentAlignment.MiddleCenter,
            LinkColor = Color.FromArgb(99, 102, 241)
        };
        _lnkShop.LinkClicked += (s, e) => OpenShop(null);

        _rightPanel.Controls.AddRange(new Control[]
        {
            _lblTitle, _lblSubtitle,
            _lblUser, _txtUsername,
            _lblPass, _txtPassword,
            _lblError, _btnLogin,
            separator, _lnkShop
        });

        Controls.AddRange(new Control[] { _leftPanel, _rightPanel });

        // Enter key support
        AcceptButton = _btnLogin;
    }

    private Label MakeLabel(string text, int y) => new Label
    {
        Text = text,
        Font = new Font("Segoe UI", 10, FontStyle.Bold),
        ForeColor = Color.FromArgb(70, 70, 90),
        Bounds = new Rectangle(50, y, 380, 22)
    };

    private TextBox MakeTextBox(int y, bool password) => new TextBox
    {
        Bounds = new Rectangle(50, y, 380, 38),
        Font = new Font("Segoe UI", 12),
        PasswordChar = password ? '●' : '\0',
        BorderStyle = BorderStyle.FixedSingle,
        BackColor = Color.FromArgb(248, 248, 255)
    };

    private void BtnLogin_Click(object? sender, EventArgs e)
    {
        _lblError.Text = "";
        var user = _auth.Login(_txtUsername.Text.Trim(), _txtPassword.Text.Trim());
        if (user == null)
        {
            _lblError.Text = "Invalid username or password";
            return;
        }

        if (user.Role == Models.UserRole.Admin)
        {
            Hide();
            var dash = new DashboardForm(_db);
            dash.FormClosed += (s, a) => Close();
            dash.Show();
        }
        else
        {
            OpenShop(user);
        }
    }

    private void OpenShop(Models.AppUser? user)
    {
        Hide();
        var shop = new Customer.ShopForm(_db, user);
        shop.FormClosed += (s, a) => Close();
        shop.Show();
    }
}
