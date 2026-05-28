using System.Drawing.Drawing2D;
using RestaurantERP.Forms;
using RestaurantERP.Models;

namespace RestaurantERP.Helpers;

/// <summary>
/// Professional dashboard UI — sidebar, metrics, charts, and navigation.
/// </summary>
public static class DashboardHelper
{
    private const int SidebarWidth = 272;

    public record NavEntry(string Text, string Icon, Action Open, bool IsHome = false);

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
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, SidebarWidth));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

        var sidebar = BuildSidebar(roleTag, navItems, onLogout);
        var main = new Panel { Dock = DockStyle.Fill, BackColor = UiHelper.Background };

        var topBar = BuildTopBar(userDisplayName, userEmail);
        homeContent.Dock = DockStyle.Fill;

        var contentHost = new Panel { Dock = DockStyle.Fill, Padding = new Padding(28, 20, 28, 28) };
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
            Padding = new Padding(14, 18, 14, 14)
        };

        var logoPanel = new Panel
        {
            Height = 88,
            Dock = DockStyle.Top,
            BackColor = Color.Transparent,
            Padding = new Padding(4, 0, 4, 12)
        };

        var iconBadge = new Panel
        {
            Size = new Size(44, 44),
            Location = new Point(4, 4),
            BackColor = Color.Transparent
        };
        iconBadge.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var brush = new SolidBrush(UiHelper.Primary);
            e.Graphics.FillEllipse(brush, 0, 0, 42, 42);
            TextRenderer.DrawText(e.Graphics, "R", new Font("Segoe UI", 16F, FontStyle.Bold),
                new Rectangle(0, 0, 42, 42), Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        };

        var title = new Label
        {
            Text = "Restaurant ERP",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
            Location = new Point(52, 6),
            Size = new Size(200, 22),
            AutoEllipsis = false
        };
        var roleLbl = new Label
        {
            Text = roleTag.ToUpperInvariant(),
            ForeColor = Color.FromArgb(148, 163, 184),
            Font = new Font("Segoe UI", 8F, FontStyle.Bold),
            Location = new Point(54, 30),
            AutoSize = true
        };
        var tagline = new Label
        {
            Text = "Management System",
            ForeColor = Color.FromArgb(100, 116, 139),
            Font = new Font("Segoe UI", 8F),
            Location = new Point(54, 48),
            Size = new Size(200, 16)
        };
        logoPanel.Controls.AddRange(new Control[] { iconBadge, title, roleLbl, tagline });

        var navPanel = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            Padding = new Padding(0, 8, 0, 8)
        };

        var navFlow = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoSize = true,
            Width = SidebarWidth - 40
        };

        Button? activeBtn = null;
        Button? homeBtn = null;

        foreach (var item in navItems)
        {
            var btn = CreateSidebarNavButton($"{item.Icon}   {item.Text}");
            var captured = item;
            btn.Click += (_, _) =>
            {
                if (captured.IsHome)
                {
                    SetActiveNav(activeBtn, btn);
                    activeBtn = btn;
                    captured.Open();
                    return;
                }

                captured.Open();
                if (homeBtn != null)
                {
                    SetActiveNav(activeBtn, homeBtn);
                    activeBtn = homeBtn;
                }
            };

            navFlow.Controls.Add(btn);
            if (captured.IsHome)
            {
                homeBtn = btn;
                SetActiveNav(null, btn);
                activeBtn = btn;
            }
        }

        navPanel.Controls.Add(navFlow);

        var btnLogout = CreateSidebarNavButton("🚪   Logout");
        btnLogout.Height = 44;
        btnLogout.Click += (_, _) => onLogout();

        var sideLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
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
        if (previous != null && previous != current)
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
            Width = SidebarWidth - 44,
            Height = 44,
            FlatStyle = FlatStyle.Flat,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(14, 0, 8, 0),
            BackColor = Color.Transparent,
            ForeColor = Color.FromArgb(203, 213, 225),
            Font = new Font("Segoe UI", 9.75F),
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 0, 0, 4)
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
            Height = 76,
            BackColor = UiHelper.Card,
            Padding = new Padding(24, 16, 24, 16)
        };
        bar.Paint += (_, e) =>
        {
            using var pen = new Pen(UiHelper.Border);
            e.Graphics.DrawLine(pen, 0, bar.Height - 1, bar.Width, bar.Height - 1);
        };

        var searchHost = new Panel
        {
            Size = new Size(400, 40),
            BackColor = UiHelper.InputBg,
            Anchor = AnchorStyles.None
        };
        searchHost.Paint += (_, e) => PaintRounded(e.Graphics, searchHost.ClientRectangle, 8, UiHelper.InputBg, UiHelper.Border);

        var searchIcon = new Label
        {
            Text = "🔍",
            AutoSize = true,
            Location = new Point(12, 9),
            BackColor = Color.Transparent
        };
        var search = new TextBox
        {
            Location = new Point(40, 8),
            Width = 348,
            Height = 24,
            BorderStyle = BorderStyle.None,
            BackColor = UiHelper.InputBg,
            Font = new Font("Segoe UI", 10F),
            PlaceholderText = "Search orders, items, employees..."
        };
        searchHost.Controls.Add(searchIcon);
        searchHost.Controls.Add(search);

        var profile = new Panel
        {
            Size = new Size(210, 44),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            BackColor = Color.Transparent
        };
        var avatar = new Panel
        {
            Size = new Size(40, 40),
            Location = new Point(0, 2),
            BackColor = Color.Transparent
        };
        avatar.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var brush = new SolidBrush(UiHelper.Primary);
            e.Graphics.FillEllipse(brush, 0, 0, 38, 38);
            var initial = name.Length > 0 ? name[0].ToString().ToUpper() : "U";
            TextRenderer.DrawText(e.Graphics, initial, new Font("Segoe UI", 12F, FontStyle.Bold),
                new Rectangle(0, 0, 38, 38), Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        };
        profile.Controls.Add(avatar);
        profile.Controls.Add(new Label
        {
            Text = name,
            Location = new Point(48, 6),
            AutoSize = true,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = UiHelper.TextDark
        });
        profile.Controls.Add(new Label
        {
            Text = email,
            Location = new Point(48, 24),
            AutoSize = true,
            Font = new Font("Segoe UI", 8F),
            ForeColor = UiHelper.TextMuted
        });

        bar.Controls.Add(searchHost);
        bar.Controls.Add(profile);
        bar.Resize += (_, _) =>
        {
            searchHost.Location = new Point(Math.Max(24, (bar.Width - searchHost.Width) / 2), 16);
            profile.Location = new Point(bar.Width - profile.Width - 24, 14);
        };
        searchHost.Location = new Point((bar.Width - searchHost.Width) / 2, 16);
        profile.Location = new Point(bar.Width - profile.Width - 24, 14);

        return bar;
    }

    public static Panel CreateMetricCard(string title, string value, string? trend, Color accentColor, string iconText)
    {
        var card = new Panel
        {
            Size = new Size(182, 124),
            Margin = new Padding(0, 0, 16, 16),
            BackColor = UiHelper.Card,
            MinimumSize = new Size(160, 120)
        };
        card.Paint += (_, e) => PaintRounded(e.Graphics, card.ClientRectangle, 10, UiHelper.Card, UiHelper.Border);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = string.IsNullOrWhiteSpace(trend) ? 2 : 3,
            Padding = new Padding(14, 12, 12, 10)
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 42F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        if (!string.IsNullOrWhiteSpace(trend))
        {
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        }

        var lblTitle = new Label
        {
            Text = title,
            Font = new Font("Segoe UI", 8.5F),
            ForeColor = UiHelper.TextMuted,
            AutoSize = false,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true,
            Margin = new Padding(0, 0, 8, 0)
        };

        var iconPanel = new Panel
        {
            Size = new Size(38, 38),
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            BackColor = Color.Transparent
        };
        iconPanel.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var brush = new SolidBrush(Color.FromArgb(35, accentColor));
            e.Graphics.FillEllipse(brush, 2, 2, 34, 34);
            TextRenderer.DrawText(e.Graphics, iconText, new Font("Segoe UI Emoji", 11F),
                new Rectangle(2, 2, 34, 34), accentColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        };

        var lblValue = new Label
        {
            Text = value,
            Font = new Font("Segoe UI", 20F, FontStyle.Bold),
            ForeColor = UiHelper.TextDark,
            AutoSize = true,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 6, 0, 0)
        };

        layout.Controls.Add(lblTitle, 0, 0);
        layout.Controls.Add(iconPanel, 1, 0);
        layout.SetRowSpan(iconPanel, string.IsNullOrWhiteSpace(trend) ? 2 : 2);
        layout.Controls.Add(lblValue, 0, 1);

        if (!string.IsNullOrWhiteSpace(trend))
        {
            var lblTrend = new Label
            {
                Text = trend,
                Font = new Font("Segoe UI", 8F),
                ForeColor = trend.Contains('+') ? Color.FromArgb(22, 163, 74) : UiHelper.TextMuted,
                AutoSize = true,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 4, 0, 0)
            };
            layout.Controls.Add(lblTrend, 0, 2);
            layout.SetColumnSpan(lblTrend, 2);
        }

        card.Controls.Add(layout);
        return card;
    }

    public static Panel CreateQuickAction(string title, string icon, Color accent, EventHandler onClick)
    {
        var card = new Panel
        {
            Size = new Size(230, 76),
            Margin = new Padding(0, 0, 14, 14),
            BackColor = UiHelper.Card,
            Cursor = Cursors.Hand,
            Padding = new Padding(14)
        };
        card.Paint += (_, e) => PaintRounded(e.Graphics, card.ClientRectangle, 10, UiHelper.Card, UiHelper.Border);
        card.Click += onClick;
        card.MouseEnter += (_, _) => card.BackColor = Color.FromArgb(255, 251, 245);
        card.MouseLeave += (_, _) => card.BackColor = UiHelper.Card;

        var iconPanel = new Panel
        {
            Size = new Size(44, 44),
            Location = new Point(14, 14),
            BackColor = Color.Transparent,
            Cursor = Cursors.Hand
        };
        iconPanel.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var brush = new SolidBrush(Color.FromArgb(40, accent));
            PaintRounded(e.Graphics, new Rectangle(0, 0, 44, 44), 10, Color.FromArgb(255, 237, 213), Color.Transparent);
            TextRenderer.DrawText(e.Graphics, icon, new Font("Segoe UI Emoji", 14F),
                new Rectangle(0, 0, 44, 44), accent,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        };
        iconPanel.Click += onClick;

        var text = new Label
        {
            Text = title,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            ForeColor = UiHelper.TextDark,
            AutoSize = true,
            Location = new Point(68, 28),
            Cursor = Cursors.Hand
        };
        text.Click += onClick;

        card.Controls.Add(iconPanel);
        card.Controls.Add(text);
        return card;
    }

    public static Panel CreateLowStockPanel(IEnumerable<InventoryItem> items)
    {
        var card = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = UiHelper.Card,
            MinimumSize = new Size(280, 300)
        };
        card.Paint += (_, e) => PaintRounded(e.Graphics, card.ClientRectangle, 12, UiHelper.Card, UiHelper.Border);

        var cardLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(18, 16, 18, 16)
        };
        cardLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        cardLayout.Controls.Add(new Label
        {
            Text = "Low Stock Alerts",
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            ForeColor = UiHelper.TextDark,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 12)
        }, 0, 0);

        var body = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
        var lowItems = items.ToList();

        if (!lowItems.Any())
        {
            var emptyBox = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(248, 250, 252),
                Padding = new Padding(20, 24, 20, 24)
            };
            emptyBox.Paint += (_, e) =>
                PaintRounded(e.Graphics, emptyBox.ClientRectangle, 10, Color.FromArgb(248, 250, 252), UiHelper.Border);

            var emptyLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5
            };
            emptyLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 18F));
            emptyLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            emptyLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            emptyLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            emptyLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 18F));

            emptyLayout.Controls.Add(new Panel(), 0, 0);
            emptyLayout.Controls.Add(new Label
            {
                Text = "✅",
                Font = new Font("Segoe UI Emoji", 32F),
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = true,
                Anchor = AnchorStyles.None,
                Margin = new Padding(0, 0, 0, 10)
            }, 0, 1);
            emptyLayout.Controls.Add(new Label
            {
                Text = "All stock levels are healthy",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = UiHelper.TextDark,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = true,
                MaximumSize = new Size(320, 0),
                Margin = new Padding(8, 0, 8, 4)
            }, 0, 2);
            emptyLayout.Controls.Add(new Label
            {
                Text = "No reorder needed right now",
                Font = new Font("Segoe UI", 9F),
                ForeColor = UiHelper.TextMuted,
                TextAlign = ContentAlignment.MiddleCenter,
                AutoSize = true,
                MaximumSize = new Size(320, 0),
                Margin = new Padding(8, 0, 8, 0)
            }, 0, 3);
            emptyLayout.Controls.Add(new Panel(), 0, 4);
            emptyBox.Controls.Add(emptyLayout);
            body.Controls.Add(emptyBox);
        }
        else
        {
            var list = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(0, 4, 0, 0)
            };

            foreach (var item in lowItems)
            {
                var row = new Panel
                {
                    Width = 280,
                    Height = 68,
                    Margin = new Padding(0, 0, 0, 10),
                    BackColor = Color.FromArgb(254, 242, 242)
                };
                row.Paint += (_, e) =>
                    PaintRounded(e.Graphics, row.ClientRectangle, 8, Color.FromArgb(254, 242, 242), Color.FromArgb(254, 202, 202));

                var rowLayout = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 2,
                    RowCount = 2,
                    Padding = new Padding(12, 10, 12, 10)
                };
                rowLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
                rowLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 72F));
                rowLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                rowLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

                rowLayout.Controls.Add(new Label
                {
                    Text = item.ItemName,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    ForeColor = UiHelper.TextDark,
                    AutoSize = true,
                    Dock = DockStyle.Fill,
                    Margin = new Padding(0, 0, 8, 0)
                }, 0, 0);

                rowLayout.Controls.Add(new Label
                {
                    Text = $"{item.Quantity:g} {item.Unit} LEFT",
                    Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(220, 38, 38),
                    TextAlign = ContentAlignment.TopRight,
                    AutoSize = true,
                    Dock = DockStyle.Fill
                }, 1, 0);

                var reorderLbl = new Label
                {
                    Text = $"Reorder at {item.ReorderLevel} {item.Unit}",
                    Font = new Font("Segoe UI", 8F),
                    ForeColor = UiHelper.TextMuted,
                    AutoSize = true,
                    Dock = DockStyle.Fill,
                    Margin = new Padding(0, 6, 0, 0)
                };
                rowLayout.Controls.Add(reorderLbl, 0, 1);
                rowLayout.SetColumnSpan(reorderLbl, 2);

                row.Controls.Add(rowLayout);
                list.Controls.Add(row);
            }

            body.Controls.Add(list);
        }

        cardLayout.Controls.Add(body, 0, 1);
        card.Controls.Add(cardLayout);
        return card;
    }

    public static Panel CreateSalesChartPanel(decimal[] last7Days)
    {
        var card = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = UiHelper.Card,
            Padding = new Padding(20),
            MinimumSize = new Size(400, 300)
        };
        card.Paint += (s, e) =>
        {
            PaintRounded(e.Graphics, card.ClientRectangle, 12, UiHelper.Card, UiHelper.Border);

            var chartArea = new Rectangle(56, 56, card.Width - 90, card.Height - 100);
            if (chartArea.Width <= 20 || chartArea.Height <= 20) return;

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var max = last7Days.Max();
            var hasData = max > 0;

            if (!hasData)
            {
                TextRenderer.DrawText(g, "No sales data yet — create orders to see trends",
                    new Font("Segoe UI", 10F), chartArea, UiHelper.TextMuted,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                return;
            }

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
                using var fillBrush = new SolidBrush(Color.FromArgb(50, 234, 88, 12));
                using var path = new GraphicsPath();
                path.AddLines(points.ToArray());
                path.AddLine(points[^1].X, chartArea.Bottom, points[0].X, chartArea.Bottom);
                path.CloseFigure();
                g.FillPath(fillBrush, path);

                using var linePen = new Pen(UiHelper.Primary, 2.5f);
                g.DrawLines(linePen, points.ToArray());
                foreach (var p in points)
                {
                    g.FillEllipse(Brushes.White, p.X - 5, p.Y - 5, 10, 10);
                    g.DrawEllipse(linePen, p.X - 5, p.Y - 5, 10, 10);
                }
            }
        };

        card.Controls.Add(new Label
        {
            Text = "Sales Overview",
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            ForeColor = UiHelper.TextDark,
            AutoSize = true,
            Location = new Point(20, 16)
        });
        card.Controls.Add(new Label
        {
            Text = "Last 7 days",
            Font = new Font("Segoe UI", 8.5F),
            ForeColor = UiHelper.TextMuted,
            AutoSize = true,
            Location = new Point(20, 38)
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
            Width = 900
        };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var welcomeRow = new TableLayoutPanel
        {
            ColumnCount = 2,
            AutoSize = true,
            Dock = DockStyle.Top,
            Margin = new Padding(0, 0, 0, 24)
        };
        welcomeRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        welcomeRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        var welcomeText = new Panel { AutoSize = true, Dock = DockStyle.Fill, MinimumSize = new Size(400, 72) };
        welcomeText.Controls.Add(new Label
        {
            Text = $"Welcome back, {AppServices.CurrentUser?.Username ?? "Admin"} 👋",
            Font = new Font("Segoe UI", 22F, FontStyle.Bold),
            ForeColor = UiHelper.TextDark,
            AutoSize = true,
            Location = new Point(0, 0),
            MaximumSize = new Size(700, 0)
        });
        welcomeText.Controls.Add(new Label
        {
            Text = "Here's what's happening in your restaurant today.",
            Font = new Font("Segoe UI", 10.5F),
            ForeColor = UiHelper.TextMuted,
            AutoSize = true,
            Location = new Point(2, 40),
            MaximumSize = new Size(600, 0)
        });

        var btnReports = UiHelper.CreatePrimaryButton("📄  View Reports", 160);
        btnReports.Height = 44;
        btnReports.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnReports.Click += (_, _) => openReports();

        welcomeRow.Controls.Add(welcomeText, 0, 0);
        welcomeRow.Controls.Add(btnReports, 1, 0);
        welcomeRow.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var reports = AppServices.ReportService;
        var metrics = new FlowLayoutPanel
        {
            AutoSize = true,
            WrapContents = true,
            Dock = DockStyle.Top,
            Margin = new Padding(0, 0, 0, 8)
        };
        metrics.Controls.Add(CreateMetricCard("Total Orders", reports.GetTotalOrderCount().ToString("N0"),
            "+12.4% this week", Color.FromArgb(59, 130, 246), "🛍"));
        metrics.Controls.Add(CreateMetricCard("Total Revenue", $"${reports.GetTotalRevenue():N0}",
            "+8.1% vs last week", Color.FromArgb(16, 185, 129), "💰"));
        metrics.Controls.Add(CreateMetricCard("Menu Items", reports.GetMenuItemCount().ToString(),
            null, UiHelper.Primary, "🍽"));
        metrics.Controls.Add(CreateMetricCard("Low Stock", reports.GetLowStockItems().Count.ToString(),
            null, Color.FromArgb(239, 68, 68), "⚠"));
        metrics.Controls.Add(CreateMetricCard("Employees", reports.GetEmployeeCount().ToString(),
            null, Color.FromArgb(139, 92, 246), "👥"));
        metrics.Controls.Add(CreateMetricCard("Pending Orders", reports.GetPendingOrderCount().ToString(),
            null, Color.FromArgb(245, 158, 11), "⏱"));

        var quick = new FlowLayoutPanel
        {
            AutoSize = true,
            Dock = DockStyle.Top,
            Margin = new Padding(0, 4, 0, 20)
        };
        quick.Controls.Add(CreateQuickAction("Add Menu Item", "➕", UiHelper.Primary, (_, _) => OpenDialog(new MenuManagementForm())));
        quick.Controls.Add(CreateQuickAction("View Orders", "👁", UiHelper.Primary, (_, _) => OpenDialog(new OrderManagementForm())));
        quick.Controls.Add(CreateQuickAction("Manage Inventory", "📦", UiHelper.Primary, (_, _) => OpenDialog(new InventoryManagementForm())));
        quick.Controls.Add(CreateQuickAction("Generate Report", "📊", UiHelper.Primary, (_, _) => openReports()));

        var bottom = new TableLayoutPanel
        {
            AutoSize = true,
            Dock = DockStyle.Top,
            ColumnCount = 2,
            Height = 320,
            Margin = new Padding(0, 0, 0, 16)
        };
        bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 67F));
        bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
        bottom.Controls.Add(CreateSalesChartPanel(reports.GetLast7DaysRevenue()), 0, 0);
        bottom.Controls.Add(CreateLowStockPanel(reports.GetLowStockItems()), 1, 0);

        layout.Controls.Add(welcomeRow, 0, 0);
        layout.Controls.Add(metrics, 0, 1);
        layout.Controls.Add(quick, 0, 2);
        layout.Controls.Add(bottom, 0, 3);

        scroll.Controls.Add(layout);
        scroll.Resize += (_, _) => layout.Width = Math.Max(600, scroll.ClientSize.Width - 40);
        return scroll;
    }

    public static Panel BuildCashierHomeContent()
    {
        var reports = AppServices.ReportService;
        var scroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = UiHelper.Background };
        var layout = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 1 };

        var welcome = new Panel { Height = 70, Dock = DockStyle.Top };
        welcome.Controls.Add(new Label
        {
            Text = $"Welcome, {AppServices.CurrentUser?.Username ?? "Cashier"} 👋",
            Font = new Font("Segoe UI", 22F, FontStyle.Bold),
            ForeColor = UiHelper.TextDark,
            AutoSize = true,
            Location = new Point(0, 0)
        });
        welcome.Controls.Add(new Label
        {
            Text = "Process orders and payments efficiently.",
            Font = new Font("Segoe UI", 10F),
            ForeColor = UiHelper.TextMuted,
            AutoSize = true,
            Location = new Point(2, 40)
        });

        var metrics = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Top, Margin = new Padding(0, 16, 0, 8) };
        metrics.Controls.Add(CreateMetricCard("Today's Orders", reports.GetTotalOrdersToday().ToString(), null,
            Color.FromArgb(59, 130, 246), "🛍"));
        metrics.Controls.Add(CreateMetricCard("Today's Revenue", $"${reports.GetTotalRevenueToday():N0}", null,
            Color.FromArgb(16, 185, 129), "💰"));
        metrics.Controls.Add(CreateMetricCard("Pending", reports.GetPendingOrderCount().ToString(), null,
            Color.FromArgb(245, 158, 11), "⏱"));

        var quick = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Top };
        quick.Controls.Add(CreateQuickAction("Create Order", "➕", UiHelper.Primary, (_, _) => OpenDialog(new OrderManagementForm())));
        quick.Controls.Add(CreateQuickAction("Generate Bill", "💵", UiHelper.Primary, (_, _) => OpenDialog(new BillingForm())));
        quick.Controls.Add(CreateQuickAction("View Orders", "👁", UiHelper.Primary, (_, _) => OpenDialog(new OrderManagementForm())));

        layout.Controls.Add(welcome, 0, 0);
        layout.Controls.Add(metrics, 0, 1);
        layout.Controls.Add(quick, 0, 2);
        scroll.Controls.Add(layout);
        return scroll;
    }

    public static Panel BuildKitchenHomeContent()
    {
        var pending = AppServices.OrderService.GetByStatus("Pending").Count;
        var preparing = AppServices.OrderService.GetByStatus("Preparing").Count;
        var scroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = UiHelper.Background };
        var layout = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 1 };

        var welcome = new Panel { Height = 70, Dock = DockStyle.Top };
        welcome.Controls.Add(new Label
        {
            Text = $"Kitchen — {AppServices.CurrentUser?.Username ?? "Staff"} 👋",
            Font = new Font("Segoe UI", 22F, FontStyle.Bold),
            ForeColor = UiHelper.TextDark,
            AutoSize = true,
            Location = new Point(0, 0)
        });
        welcome.Controls.Add(new Label
        {
            Text = "Track and update order preparation status.",
            Font = new Font("Segoe UI", 10F),
            ForeColor = UiHelper.TextMuted,
            AutoSize = true,
            Location = new Point(2, 40)
        });

        var metrics = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Top, Margin = new Padding(0, 16, 0, 8) };
        metrics.Controls.Add(CreateMetricCard("Pending", pending.ToString(), null, Color.FromArgb(245, 158, 11), "⏱"));
        metrics.Controls.Add(CreateMetricCard("Preparing", preparing.ToString(), null, UiHelper.Primary, "🍳"));

        var quick = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Top };
        quick.Controls.Add(CreateQuickAction("Pending Orders", "📋", UiHelper.Primary, (_, _) => OpenDialog(new KitchenOrderForm())));
        quick.Controls.Add(CreateQuickAction("Update Status", "✔", UiHelper.Primary, (_, _) => OpenDialog(new KitchenOrderForm())));

        layout.Controls.Add(welcome, 0, 0);
        layout.Controls.Add(metrics, 0, 1);
        layout.Controls.Add(quick, 0, 2);
        scroll.Controls.Add(layout);
        return scroll;
    }

    public static string FormatDisplayName(string user)
    {
        if (string.IsNullOrWhiteSpace(user)) return "User";
        return user.Length == 1
            ? $"{char.ToUpper(user[0])} User"
            : $"{char.ToUpper(user[0])}{user[1..]} User";
    }

    private static void PaintRounded(Graphics g, Rectangle bounds, int radius, Color fill, Color border)
    {
        if (bounds.Width <= 1 || bounds.Height <= 1) return;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var rect = new Rectangle(bounds.X, bounds.Y, bounds.Width - 1, bounds.Height - 1);
        using var path = RoundedRect(rect, radius);
        using var brush = new SolidBrush(fill);
        g.FillPath(brush, path);
        if (border != Color.Transparent)
        {
            using var pen = new Pen(border);
            g.DrawPath(pen, path);
        }
    }

    private static GraphicsPath RoundedRect(Rectangle rect, int radius)
    {
        var path = new GraphicsPath();
        var d = radius * 2;
        path.AddArc(rect.X, rect.Y, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    private static void OpenDialog(Form form)
    {
        form.StartPosition = FormStartPosition.CenterParent;
        form.ShowDialog();
    }
}
