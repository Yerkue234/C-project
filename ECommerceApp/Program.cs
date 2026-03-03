using ECommerceApp.Data;
using ECommerceApp.Forms.Admin;
using Microsoft.EntityFrameworkCore;

// Apply EF Core migrations / ensure DB is created
var db = new AppDbContext();
db.Database.EnsureCreated();

// Launch the login form
Application.EnableVisualStyles();
Application.SetCompatibleTextRenderingDefault(false);
Application.Run(new LoginForm(db));