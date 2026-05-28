using RestaurantERP.Helpers;

namespace RestaurantERP.Forms;

public class AdminDashboardForm : Form
{
    public AdminDashboardForm()
    {
        Text = "Restaurant ERP — Admin Dashboard";
        StartPosition = FormStartPosition.CenterScreen;

        var user = AppServices.CurrentUser?.Username ?? "Admin";
        var email = $"{user.ToLower()}@restoerp.com";

        void OpenReports() => OpenForm(new ReportsForm());

        var nav = new List<DashboardHelper.NavEntry>
        {
            new("Dashboard", "📊", () => { }, IsHome: true),
            new("Menu Management", "🍽", () => OpenForm(new MenuManagementForm())),
            new("Order Management", "📋", () => OpenForm(new OrderManagementForm())),
            new("Billing", "💰", () => OpenForm(new BillingForm())),
            new("Inventory", "📦", () => OpenForm(new InventoryManagementForm())),
            new("Suppliers", "🚚", () => OpenForm(new SupplierManagementForm())),
            new("Employees", "👥", () => OpenForm(new EmployeeManagementForm())),
            new("Reports", "📈", OpenReports),
            new("Settings", "⚙", () => MessageBox.Show(
                "Settings module can be extended in a future version.",
                "Settings", MessageBoxButtons.OK, MessageBoxIcon.Information))
        };

        DashboardHelper.BuildDashboardShell(
            this,
            "Admin",
            DashboardHelper.FormatDisplayName(user),
            email,
            nav,
            DashboardHelper.BuildAdminHomeContent(OpenReports),
            Close);
    }

    private static void OpenForm(Form form)
    {
        form.StartPosition = FormStartPosition.CenterParent;
        form.ShowDialog();
    }
}
