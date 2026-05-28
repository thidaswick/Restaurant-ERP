using RestaurantERP.Helpers;

namespace RestaurantERP.Forms;

public class CashierDashboardForm : Form
{
    public CashierDashboardForm()
    {
        Text = "Restaurant ERP - Cashier Dashboard";
        WindowState = FormWindowState.Maximized;
        BackColor = UiHelper.Background;
        StartPosition = FormStartPosition.CenterScreen;

        var user = AppServices.CurrentUser?.Username ?? "Cashier";
        Controls.Add(UiHelper.CreateHeader("Cashier Dashboard", $"Welcome, {user}"));

        var sidebar = UiHelper.CreateSidebar();
        var y = 20;
        var btnOrder = UiHelper.CreateNavButton("Create Order", y); y += 52;
        var btnBill = UiHelper.CreateNavButton("Generate Bill", y); y += 52;
        var btnView = UiHelper.CreateNavButton("View Orders", y); y += 52;
        var btnLogout = UiHelper.CreateNavButton("Logout", y + 40);
        btnLogout.BackColor = UiHelper.Primary;

        btnOrder.Click += (_, _) => OpenForm(new OrderManagementForm());
        btnBill.Click += (_, _) => OpenForm(new BillingForm());
        btnView.Click += (_, _) => OpenForm(new OrderManagementForm());
        btnLogout.Click += (_, _) => Close();

        sidebar.Controls.AddRange(new Control[] { btnOrder, btnBill, btnView, btnLogout });

        var content = new Panel { Dock = DockStyle.Fill, Padding = new Padding(30) };
        content.Controls.Add(new Label
        {
            Text = "Process customer orders and generate bills from here.",
            Font = new Font("Segoe UI", 12F),
            ForeColor = UiHelper.Sidebar,
            AutoSize = true,
            Location = new Point(30, 30)
        });

        Controls.Add(content);
        Controls.Add(sidebar);
    }

    private static void OpenForm(Form form)
    {
        form.StartPosition = FormStartPosition.CenterParent;
        form.ShowDialog();
    }
}
