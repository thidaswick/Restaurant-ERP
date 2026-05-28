using RestaurantERP.Helpers;

namespace RestaurantERP.Forms;

public class AdminDashboardForm : Form
{
    public AdminDashboardForm()
    {
        Text = "Restaurant ERP - Admin Dashboard";
        WindowState = FormWindowState.Maximized;
        BackColor = UiHelper.Background;
        StartPosition = FormStartPosition.CenterScreen;

        var user = AppServices.CurrentUser?.Username ?? "Admin";
        Controls.Add(UiHelper.CreateHeader("Admin Dashboard", $"Welcome, {user}"));

        var sidebar = UiHelper.CreateSidebar();
        var y = 20;
        var btnMenu = UiHelper.CreateNavButton("Menu Management", y); y += 52;
        var btnInventory = UiHelper.CreateNavButton("Inventory Management", y); y += 52;
        var btnSuppliers = UiHelper.CreateNavButton("Supplier Management", y); y += 52;
        var btnEmployees = UiHelper.CreateNavButton("Employee Management", y); y += 52;
        var btnReports = UiHelper.CreateNavButton("Reports", y); y += 52;
        var btnLogout = UiHelper.CreateNavButton("Logout", y + 40);
        btnLogout.BackColor = UiHelper.Primary;

        btnMenu.Click += (_, _) => OpenForm(new MenuManagementForm());
        btnInventory.Click += (_, _) => OpenForm(new InventoryManagementForm());
        btnSuppliers.Click += (_, _) => OpenForm(new SupplierManagementForm());
        btnEmployees.Click += (_, _) => OpenForm(new EmployeeManagementForm());
        btnReports.Click += (_, _) => OpenForm(new ReportsForm());
        btnLogout.Click += (_, _) => Close();

        sidebar.Controls.AddRange(new Control[]
        {
            btnMenu, btnInventory, btnSuppliers, btnEmployees, btnReports, btnLogout
        });

        var content = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(30)
        };

        var welcome = new Label
        {
            Text = "Select a module from the left menu to manage your restaurant.",
            Font = new Font("Segoe UI", 12F),
            ForeColor = UiHelper.Sidebar,
            AutoSize = true,
            Location = new Point(30, 30)
        };
        content.Controls.Add(welcome);

        Controls.Add(content);
        Controls.Add(sidebar);
    }

    private static void OpenForm(Form form)
    {
        form.StartPosition = FormStartPosition.CenterParent;
        form.ShowDialog();
    }
}
