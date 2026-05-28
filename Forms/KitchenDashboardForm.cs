using RestaurantERP.Helpers;

namespace RestaurantERP.Forms;

public class KitchenDashboardForm : Form
{
    public KitchenDashboardForm()
    {
        Text = "Restaurant ERP — Kitchen Dashboard";
        StartPosition = FormStartPosition.CenterScreen;

        var user = AppServices.CurrentUser?.Username ?? "Kitchen";
        var email = $"{user.ToLower()}@restoerp.com";

        var nav = new List<DashboardHelper.NavEntry>
        {
            new("Dashboard", "📊", () => { }, IsHome: true),
            new("Pending Orders", "📋", () => OpenForm(new KitchenOrderForm())),
            new("Update Status", "✔", () => OpenForm(new KitchenOrderForm()))
        };

        DashboardHelper.BuildDashboardShell(
            this,
            "Kitchen",
            "Kitchen Staff",
            email,
            nav,
            DashboardHelper.BuildKitchenHomeContent(),
            Close);
    }

    private static void OpenForm(Form form)
    {
        form.StartPosition = FormStartPosition.CenterParent;
        form.ShowDialog();
    }
}
