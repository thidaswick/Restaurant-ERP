using RestaurantERP.Helpers;

namespace RestaurantERP.Forms;

public class ReportsForm : Form
{
    public ReportsForm()
    {
        Text = "Reports";
        Size = new Size(700, 520);
        BackColor = UiHelper.Background;
        Controls.Add(UiHelper.CreateHeader("Reports", "Sales and inventory summary"));

        var panel = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(30, 100, 30, 30),
            BackColor = UiHelper.Card
        };

        try
        {
            var totalOrders = AppServices.ReportService.GetTotalOrdersToday();
            var revenue = AppServices.ReportService.GetTotalRevenueToday();
            var menuCount = AppServices.ReportService.GetAvailableMenuItemCount();
            var lowStock = AppServices.ReportService.GetLowStockItems();

            var y = 20;
            AddReportRow(panel, "Total Orders (Today):", totalOrders.ToString(), ref y);
            AddReportRow(panel, "Total Revenue (Today):", $"{revenue:F2}", ref y);
            AddReportRow(panel, "Daily Sales (Today):", $"{revenue:F2}", ref y);
            AddReportRow(panel, "Available Menu Items:", menuCount.ToString(), ref y);

            var lblLow = new Label
            {
                Text = "Low Stock Items:",
                Location = new Point(20, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = UiHelper.TextDark
            };
            panel.Controls.Add(lblLow);
            y += 30;

            if (!lowStock.Any())
            {
                panel.Controls.Add(new Label
                {
                    Text = "  No low stock items.",
                    Location = new Point(20, y),
                    AutoSize = true,
                    Font = new Font("Segoe UI", 10F)
                });
            }
            else
            {
                foreach (var item in lowStock)
                {
                    panel.Controls.Add(new Label
                    {
                        Text = $"  • {item.StockId} - {item.ItemName} ({item.Quantity} {item.Unit}, reorder at {item.ReorderLevel})",
                        Location = new Point(20, y),
                        AutoSize = true,
                        Font = new Font("Segoe UI", 10F),
                        ForeColor = UiHelper.Primary
                    });
                    y += 24;
                }
            }
        }
        catch (Exception ex)
        {
            panel.Controls.Add(new Label
            {
                Text = $"Error loading reports: {ex.Message}",
                Location = new Point(20, 20),
                AutoSize = true,
                ForeColor = Color.Red
            });
        }

        var btnClose = UiHelper.CreateActionButton("Close", Color.DimGray);
        btnClose.Location = new Point(20, 380);
        btnClose.Click += (_, _) => Close();
        panel.Controls.Add(btnClose);

        Controls.Add(panel);
    }

    private static void AddReportRow(Panel panel, string label, string value, ref int y)
    {
        panel.Controls.Add(new Label
        {
            Text = label,
            Location = new Point(20, y),
            AutoSize = true,
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            ForeColor = UiHelper.Sidebar
        });
        panel.Controls.Add(new Label
        {
            Text = value,
            Location = new Point(280, y),
            AutoSize = true,
            Font = new Font("Segoe UI", 11F),
            ForeColor = UiHelper.Primary
        });
        y += 36;
    }
}
