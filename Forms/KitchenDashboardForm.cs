using RestaurantERP.Helpers;

namespace RestaurantERP.Forms;

public class KitchenDashboardForm : Form
{
    public KitchenDashboardForm()
    {
        Text = "Restaurant ERP - Kitchen Dashboard";
        WindowState = FormWindowState.Maximized;
        BackColor = UiHelper.Background;
        StartPosition = FormStartPosition.CenterScreen;

        var user = AppServices.CurrentUser?.Username ?? "Kitchen Staff";
        Controls.Add(UiHelper.CreateHeader("Kitchen Dashboard", $"Welcome, {user}"));

        var sidebar = UiHelper.CreateSidebar();
        var y = 20;
        var btnPending = UiHelper.CreateNavButton("View Pending Orders", y); y += 52;
        var btnUpdate = UiHelper.CreateNavButton("Update Order Status", y); y += 52;
        var btnLogout = UiHelper.CreateNavButton("Logout", y + 40);
        btnLogout.BackColor = UiHelper.Primary;

        btnPending.Click += (_, _) => OpenKitchenForm();
        btnUpdate.Click += (_, _) => OpenKitchenForm();
        btnLogout.Click += (_, _) => Close();

        sidebar.Controls.AddRange(new Control[] { btnPending, btnUpdate, btnLogout });

        var content = new Panel { Dock = DockStyle.Fill, Padding = new Padding(30) };
        content.Controls.Add(new Label
        {
            Text = "View and update kitchen order status.",
            Font = new Font("Segoe UI", 12F),
            ForeColor = UiHelper.Sidebar,
            AutoSize = true,
            Location = new Point(30, 30)
        });

        Controls.Add(content);
        Controls.Add(sidebar);
    }

    private static void OpenKitchenForm()
    {
        var form = new KitchenOrderForm { StartPosition = FormStartPosition.CenterParent };
        form.ShowDialog();
    }
}
