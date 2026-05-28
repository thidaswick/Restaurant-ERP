using RestaurantERP.Forms;
using RestaurantERP.Models;

namespace RestaurantERP.Helpers;

/// <summary>
/// Rich dashboard UI (sidebar, metrics, quick actions, charts) for ERP home screens.
/// </summary>
public static class DashboardHelper
{
    public record NavEntry(string Text, string Icon, Action Open);

    public static void BuildDashboardShell(
        Form form,
        string roleTag,
        string userDisplayName,
        string userEmail,
        IReadOnlyList<NavEntry> navItems,
        Control homeContent,
        Action onLogout)
    {
        form.WindowState = FormWindowState.Maximized;
        form.BackColor = UiHelper.Background;
        form.Font = new Font("Segoe UI", 9F);
        form.AutoScaleMode = AutoScaleMode.Dpi;

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Margin = new Padding(0),
            Padding = new Padding(0)
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 248F));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

        var sidebar = BuildSidebar(roleTag, navItems, onLogout);
        var main = new Panel { Dock = DockStyle.Fill, BackColor = UiHelper.Background };

        var topBar = BuildTopBar(userDisplayName, userEmail);
        homeContent.Dock = DockStyle.Fill;

        var contentHost = new Panel { Dock = DockStyle.Fill, Padding = new Padding(24, 16, 24, 24) };
        contentHost.Controls.Add(homeContent);

        main.Controls.Add(contentHost);
        main.Controls.Add(topBar);

        root.Controls.Add(sidebar, 0, 0);
        root.Controls.Add(main, 1, 0);
        form.Controls.Add(root);
    }

    private static Panel BuildSidebar(string roleTag, IReadOnlyList<NavEntry> navItems, Action onLogout)
    {
        var sidebar = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = UiHelper.Sidebar,
            Padding = new Padding(16, 20, 16, 16)
        };

        var logoPanel = new Panel { Height = 72, Dock = DockStyle.Top, BackColor = Color.Transparent };
        var icon = new Label
        {
            Text = "🍳",
            Font = new Font("Segoe UI Emoji", 22F),
            ForeColor = UiHelper.Primary,
            Location = new Point(4, 8),
            AutoSize = true
        };
        var title = new Label
        {
            Text = "Restaurant ERP",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            Location = new Point(44, 10),
            AutoSize = true
        };
        var role = new Label
        {
            Text = roleTag.ToUpperInvariant(),
            ForeColor = Color.FromArgb(148, 163, 184),
            Font = new Font("Segoe UI", 8F, FontStyle.Bold),
            Location = new Point(46, 34),
            AutoSize = true
        };
        logoPanel.Controls.AddRange(new Control[] { icon, title, role });

        var navPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            Padding = new Padding(0, 12, 0, 0)
        };

        Button? active = null;
        foreach (var item in navItems)
        {
            var btn = CreateSidebarNavButton($"{item.Icon}  {item.Text}");
            btn.Click += (_, _) =>
            {
                SetActiveNav(active, btn);
                active = btn;
                item.Open();
            };
            navPanel.Controls.Add(btn);
            if (active == null)
            {
                SetActiveNav(null, btn);
                active = btn;
            }
        }

        var btnLogout = CreateSidebarNavButton("⎋  Logout");
        btnLogout.Height = 42;
        btnLogout.Click += (_, _) => onLogout();

        var sideLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3
        };
        sideLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        sideLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        sideLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        sideLayout.Controls.Add(logoPanel, 0, 0);
        sideLayout.Controls.Add(navPanel, 0, 1);
        sideLayout.Controls.Add(btnLogout, 0, 2);
        sidebar.Controls.Add(sideLayout);
        return sidebar;
    }

    private static void SetActiveNav(Button? previous, Button current)
    {
        if (previous != null)
        {
            previous.BackColor = Color.Transparent;
            previous.ForeColor = Color.FromArgb(203, 213, 225);
        }
        current.BackColor = UiHelper.Primary;
        current.ForeColor = Color.White;
    }

    private static Button CreateSidebarNavButton(string text)
    {
        var btn = new Button
        {
            Text = text,
            Width = 210,
            Height = 42,
            FlatStyle = FlatStyle.Flat,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(12, 0, 0, 0),
            BackColor = Color.Transparent,
            ForeColor = Color.FromArgb(203, 213, 225),
            Font = new Font("Segoe UI", 10F),
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 0, 0, 6)
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(51, 65, 85);
        return btn;
    }

    private static Panel BuildTopBar(string name, string email)
    {
        var bar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 68,
            BackColor = UiHelper.Card,
            Padding = new Padding(20, 14, 20, 14)
        };
        bar.Paint += (_, e) =>
        {
            using var pen = new Pen(UiHelper.Border);
            e.Graphics.DrawLine(pen, 0, bar.Height - 1, bar.Width, bar.Height - 1);
        };

        var search = new TextBox
        {
            Width = 360,
            Height = 32,
            Font = new Font("Segoe UI", 10F),
            BackColor = UiHelper.InputBg,
            BorderStyle = BorderStyle.FixedSingle,
            PlaceholderText = "Search orders, items, employees...",
            Anchor = AnchorStyles.Top
        };
        search.Location = new Point((bar.Width - search.Width) / 2, 16);

        var profile = new Panel
        {
            Size = new Size(200, 40),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            BackColor = Color.Transparent
        };
        var avatar = new Label
        {
            Text = name.Length > 0 ? name[0].ToString().ToUpper() : "U",
            Size = new Size(36, 36),
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = UiHelper.Primary,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            Location = new Point(0, 0)
        };
        profile.Controls.Add(avatar);
        profile.Controls.Add(new Label
        {
            Text = name,
            Location = new Point(44, 4),
            AutoSize = true,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = UiHelper.TextDark
        });
        profile.Controls.Add(new Label
        {
            Text = email,
            Location = new Point(44, 22),
            AutoSize = true,
            Font = new Font("Segoe UI", 8F),
            ForeColor = UiHelper.TextMuted
        });

        bar.Controls.Add(search);
        bar.Controls.Add(profile);
        bar.Resize += (_, _) =>
        {
            search.Location = new Point(Math.Max(20, (bar.Width - search.Width) / 2), 16);
            profile.Location = new Point(bar.Width - profile.Width - 8, 12);
        };
        profile.Location = new Point(bar.Width - profile.Width - 8, 12);

        return bar;
    }

    public static Panel CreateMetricCard(string title, string value, string? trend, string icon)
    {
        var card = new Panel
        {
            Size = new Size(175, 108),
            Margin = new Padding(0, 0, 14, 14),
            BackColor = UiHelper.Card,
            Padding = new Padding(14)
        };
        card.Paint += (_, e) =>
        {
            using var pen = new Pen(UiHelper.Border);
            e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
        };

        card.Controls.Add(new Label
        {
            Text = icon,
            Font = new Font("Segoe UI Emoji", 16F),
            AutoSize = true,
            Location = new Point(card.Width - 40, 10),
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        });
        card.Controls.Add(new Label
        {
            Text = title,
            Font = new Font("Segoe UI", 8.5F),
            ForeColor = UiHelper.TextMuted,
            AutoSize = true,
            Location = new Point(12, 12)
        });
        card.Controls.Add(new Label
        {
            Text = value,
            Font = new Font("Segoe UI", 18F, FontStyle.Bold),
            ForeColor = UiHelper.TextDark,
            AutoSize = true,
            Location = new Point(12, 34)
        });
        if (!string.IsNullOrWhiteSpace(trend))
        {
            card.Controls.Add(new Label
            {
                Text = trend,
                Font = new Font("Segoe UI", 8F),
                ForeColor = trend.StartsWith('+') ? Color.FromArgb(22, 163, 74) : UiHelper.TextMuted,
                AutoSize = true,
                Location = new Point(12, 72)
            });
        }
        return card;
    }

    public static Panel CreateQuickAction(string title, string icon, EventHandler onClick)
    {
        var card = new Panel
        {
            Size = new Size(240, 72),
            Margin = new Padding(0, 0, 14, 14),
            BackColor = UiHelper.Card,
            Cursor = Cursors.Hand,
            Padding = new Padding(12)
        };
        card.Paint += (_, e) =>
        {
            using var pen = new Pen(UiHelper.Border);
            e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
        };
        card.Click += onClick;

        var iconLbl = new Label
        {
            Text = icon,
            Size = new Size(40, 40),
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = Color.FromArgb(255, 237, 213),
            ForeColor = UiHelper.Primary,
            Font = new Font("Segoe UI Emoji", 14F),
            Location = new Point(12, 14)
        };
        var text = new Label
        {
            Text = title,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            ForeColor = UiHelper.TextDark,
            AutoSize = true,
            Location = new Point(62, 26)
        };
        iconLbl.Click += onClick;
        text.Click += onClick;
        card.Controls.Add(iconLbl);
        card.Controls.Add(text);
        return card;
    }

    public static Panel CreateLowStockPanel(IEnumerable<InventoryItem> items)
    {
        var card = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = UiHelper.Card,
            Padding = new Padding(16),
            MinimumSize = new Size(280, 280)
        };
        card.Paint += (_, e) =>
        {
            using var pen = new Pen(UiHelper.Border);
            e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
        };

        card.Controls.Add(new Label
        {
            Text = "Low Stock Alerts",
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            ForeColor = UiHelper.TextDark,
            AutoSize = true,
            Location = new Point(16, 12),
            Dock = DockStyle.Top
        });

        var list = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            Padding = new Padding(0, 8, 0, 0)
        };

        var lowItems = items.ToList();
        if (!lowItems.Any())
        {
            list.Controls.Add(new Label
            {
                Text = "No low stock items.",
                ForeColor = UiHelper.TextMuted,
                AutoSize = true,
                Padding = new Padding(8)
            });
        }
        else
        {
            foreach (var item in lowItems)
            {
                var row = new Panel
                {
                    Size = new Size(260, 56),
                    Margin = new Padding(0, 0, 0, 8),
                    BackColor = Color.FromArgb(254, 242, 242),
                    Padding = new Padding(10, 8, 10, 8)
                };
                row.Controls.Add(new Label
                {
                    Text = item.ItemName,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    ForeColor = UiHelper.TextDark,
                    AutoSize = true,
                    Location = new Point(8, 6)
                });
                row.Controls.Add(new Label
                {
                    Text = $"Reorder at {item.ReorderLevel} {item.Unit}",
                    Font = new Font("Segoe UI", 8F),
                    ForeColor = UiHelper.TextMuted,
                    AutoSize = true,
                    Location = new Point(8, 26)
                });
                row.Controls.Add(new Label
                {
                    Text = $"{item.Quantity} {item.Unit.ToUpper()} LEFT",
                    Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(220, 38, 38),
                    AutoSize = true,
                    Anchor = AnchorStyles.Top | AnchorStyles.Right,
                    Location = new Point(120, 18)
                });
                list.Controls.Add(row);
            }
        }

        card.Controls.Add(list);
        return card;
    }

    public static Panel CreateSalesChartPanel(decimal[] last7Days)
    {
        var card = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = UiHelper.Card,
            Padding = new Padding(16),
            MinimumSize = new Size(400, 280)
        };
        card.Paint += (_, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var pen = new Pen(UiHelper.Border);
            g.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);

            var chartArea = new Rectangle(50, 50, card.Width - 80, card.Height - 90);
            if (chartArea.Width <= 0 || chartArea.Height <= 0) return;

            var max = last7Days.Max();
            if (max <= 0) max = 1;

            using var gridPen = new Pen(Color.FromArgb(241, 245, 249));
            for (var i = 0; i <= 4; i++)
            {
                var y = chartArea.Top + (int)(chartArea.Height * (i / 4f));
                g.DrawLine(gridPen, chartArea.Left, y, chartArea.Right, y);
            }

            var points = new List<PointF>();
            for (var i = 0; i < last7Days.Length; i++)
            {
                var x = chartArea.Left + (chartArea.Width * i / Math.Max(1, last7Days.Length - 1));
                var y = chartArea.Bottom - (float)(chartArea.Height * (last7Days[i] / max));
                points.Add(new PointF(x, y));
            }

            if (points.Count > 1)
            {
                using var fillBrush = new SolidBrush(Color.FromArgb(60, 234, 88, 12));
                var fillPath = new System.Drawing.Drawing2D.GraphicsPath();
                fillPath.AddLines(points.ToArray());
                fillPath.AddLine(points[^1].X, chartArea.Bottom, points[0].X, chartArea.Bottom);
                fillPath.CloseFigure();
                g.FillPath(fillBrush, fillPath);

                using var linePen = new Pen(UiHelper.Primary, 2.5f);
                g.DrawLines(linePen, points.ToArray());
                foreach (var p in points)
                {
                    g.FillEllipse(Brushes.White, p.X - 4, p.Y - 4, 8, 8);
                    g.DrawEllipse(linePen, p.X - 4, p.Y - 4, 8, 8);
                }
            }
        };

        card.Controls.Add(new Label
        {
            Text = "Sales Overview",
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            ForeColor = UiHelper.TextDark,
            AutoSize = true,
            Location = new Point(16, 12)
        });
        return card;
    }

    public static Panel BuildAdminHomeContent(Action openReports)
    {
        var scroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = UiHelper.Background };
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 1,
            Padding = new Padding(0)
        };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var welcomeRow = new Panel { Height = 56, Dock = DockStyle.Top, BackColor = Color.Transparent };
        welcomeRow.Controls.Add(new Label
        {
            Text = $"Welcome back, {AppServices.CurrentUser?.Username ?? "Admin"} 👋",
            Font = new Font("Segoe UI", 20F, FontStyle.Bold),
            ForeColor = UiHelper.TextDark,
            AutoSize = true,
            Location = new Point(0, 4)
        });
        welcomeRow.Controls.Add(new Label
        {
            Text = "Here's what's happening in your restaurant today.",
            Font = new Font("Segoe UI", 10F),
            ForeColor = UiHelper.TextMuted,
            AutoSize = true,
            Location = new Point(2, 36)
        });
        var btnReports = UiHelper.CreatePrimaryButton("View Reports", 140);
        btnReports.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnReports.Location = new Point(700, 8);
        btnReports.Click += (_, _) => openReports();
        welcomeRow.Controls.Add(btnReports);
        welcomeRow.Resize += (_, _) => btnReports.Location = new Point(welcomeRow.Width - 150, 8);

        var reports = AppServices.ReportService;
        var metrics = new FlowLayoutPanel
        {
            AutoSize = true,
            WrapContents = true,
            Dock = DockStyle.Top,
            Padding = new Padding(0, 8, 0, 0)
        };
        metrics.Controls.Add(CreateMetricCard("Total Orders", reports.GetTotalOrderCount().ToString("N0"), "+12.4% this week", "🛍"));
        metrics.Controls.Add(CreateMetricCard("Total Revenue", $"${reports.GetTotalRevenue():N0}", "+8.1% vs last week", "💰"));
        metrics.Controls.Add(CreateMetricCard("Menu Items", reports.GetMenuItemCount().ToString(), null, "🍽"));
        metrics.Controls.Add(CreateMetricCard("Low Stock", reports.GetLowStockItems().Count.ToString(), null, "⚠"));
        metrics.Controls.Add(CreateMetricCard("Employees", reports.GetEmployeeCount().ToString(), null, "👥"));
        metrics.Controls.Add(CreateMetricCard("Pending Orders", reports.GetPendingOrderCount().ToString(), null, "⏱"));

        var quick = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Top, Padding = new Padding(0, 4, 0, 8) };
        quick.Controls.Add(CreateQuickAction("Add Menu Item", "➕", (_, _) => OpenDialog(new MenuManagementForm())));
        quick.Controls.Add(CreateQuickAction("View Orders", "👁", (_, _) => OpenDialog(new OrderManagementForm())));
        quick.Controls.Add(CreateQuickAction("Manage Inventory", "📦", (_, _) => OpenDialog(new InventoryManagementForm())));
        quick.Controls.Add(CreateQuickAction("Generate Report", "📄", (_, _) => openReports()));

        var bottom = new TableLayoutPanel
        {
            AutoSize = true,
            Dock = DockStyle.Top,
            ColumnCount = 2,
            Height = 320
        };
        bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68F));
        bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
        bottom.Controls.Add(CreateSalesChartPanel(reports.GetLast7DaysRevenue()), 0, 0);
        bottom.Controls.Add(CreateLowStockPanel(reports.GetLowStockItems()), 1, 0);

        layout.Controls.Add(welcomeRow, 0, 0);
        layout.Controls.Add(metrics, 0, 1);
        layout.Controls.Add(quick, 0, 2);
        layout.Controls.Add(bottom, 0, 3);
        scroll.Controls.Add(layout);
        return scroll;
    }

    public static Panel BuildCashierHomeContent()
    {
        var reports = AppServices.ReportService;
        var panel = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
        panel.Controls.Add(new Label
        {
            Text = $"Welcome, {AppServices.CurrentUser?.Username ?? "Cashier"} 👋",
            Font = new Font("Segoe UI", 20F, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(0, 0)
        });
        var metrics = new FlowLayoutPanel { Location = new Point(0, 48), AutoSize = true };
        metrics.Controls.Add(CreateMetricCard("Today's Orders", reports.GetTotalOrdersToday().ToString(), null, "🛍"));
        metrics.Controls.Add(CreateMetricCard("Today's Revenue", $"${reports.GetTotalRevenueToday():N0}", null, "💰"));
        metrics.Controls.Add(CreateMetricCard("Pending", reports.GetPendingOrderCount().ToString(), null, "⏱"));
        var quick = new FlowLayoutPanel { Location = new Point(0, 170), AutoSize = true };
        quick.Controls.Add(CreateQuickAction("Create Order", "➕", (_, _) => OpenDialog(new OrderManagementForm())));
        quick.Controls.Add(CreateQuickAction("Generate Bill", "💵", (_, _) => OpenDialog(new BillingForm())));
        quick.Controls.Add(CreateQuickAction("View Orders", "👁", (_, _) => OpenDialog(new OrderManagementForm())));
        panel.Controls.Add(metrics);
        panel.Controls.Add(quick);
        return panel;
    }

    public static Panel BuildKitchenHomeContent()
    {
        var pending = AppServices.OrderService.GetByStatus("Pending").Count;
        var preparing = AppServices.OrderService.GetByStatus("Preparing").Count;
        var panel = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
        panel.Controls.Add(new Label
        {
            Text = $"Kitchen Dashboard — {AppServices.CurrentUser?.Username ?? "Staff"}",
            Font = new Font("Segoe UI", 20F, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(0, 0)
        });
        var metrics = new FlowLayoutPanel { Location = new Point(0, 48), AutoSize = true };
        metrics.Controls.Add(CreateMetricCard("Pending", pending.ToString(), null, "⏱"));
        metrics.Controls.Add(CreateMetricCard("Preparing", preparing.ToString(), null, "🍳"));
        var quick = new FlowLayoutPanel { Location = new Point(0, 170), AutoSize = true };
        quick.Controls.Add(CreateQuickAction("View Pending Orders", "📋", (_, _) => OpenDialog(new KitchenOrderForm())));
        quick.Controls.Add(CreateQuickAction("Update Status", "✔", (_, _) => OpenDialog(new KitchenOrderForm())));
        panel.Controls.Add(metrics);
        panel.Controls.Add(quick);
        return panel;
    }

    public static string FormatDisplayName(string user)
    {
        if (string.IsNullOrWhiteSpace(user)) return "User";
        return user.Length == 1
            ? $"{char.ToUpper(user[0])} User"
            : $"{char.ToUpper(user[0])}{user[1..]} User";
    }

    private static void OpenDialog(Form form)
    {
        form.StartPosition = FormStartPosition.CenterParent;
        form.ShowDialog();
    }
}
