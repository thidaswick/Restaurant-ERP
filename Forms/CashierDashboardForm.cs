using RestaurantERP.Helpers;

namespace RestaurantERP.Forms;

public class CashierDashboardForm : Form
{
    public CashierDashboardForm()
    {
        Text = "Restaurant ERP — Cashier Dashboard";
        StartPosition = FormStartPosition.CenterScreen;

        var user = AppServices.CurrentUser?.Username ?? "Cashier";
        var email = $"{user.ToLower()}@restoerp.com";

        var nav = new List<DashboardHelper.NavEntry>
        {
            new("Dashboard", "📊", () => { }, IsHome: true),
            new("Create Order", "➕", () => OpenForm(new OrderManagementForm())),
            new("Generate Bill", "💰", () => OpenForm(new BillingForm())),
            new("View Orders", "👁", () => OpenForm(new OrderManagementForm()))
        };

        DashboardHelper.BuildDashboardShell(
            this,
            "Cashier",
            DashboardHelper.FormatDisplayName(user),
            email,
            nav,
            DashboardHelper.BuildCashierHomeContent(),
            Close);
    }

    private static void OpenForm(Form form)
    {
        form.StartPosition = FormStartPosition.CenterParent;
        form.ShowDialog();
    }
}
