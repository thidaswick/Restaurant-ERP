namespace RestaurantERP.Helpers;

/// <summary>
/// Modern UI theme inspired by Kitchen Kraft / Restaurant ERP web design.
/// </summary>
public static class UiHelper
{
    // Brand palette (warm kitchen + clean SaaS)
    public static readonly Color BrandDark = Color.FromArgb(22, 38, 34);
    public static readonly Color BrandDarkSoft = Color.FromArgb(32, 54, 48);
    public static readonly Color Primary = Color.FromArgb(234, 88, 12);
    public static readonly Color PrimaryHover = Color.FromArgb(194, 65, 12);
    public static readonly Color Accent = Color.FromArgb(16, 185, 129);
    public static readonly Color Sidebar = Color.FromArgb(15, 23, 42);
    public static readonly Color Background = Color.FromArgb(248, 250, 252);
    public static readonly Color Card = Color.White;
    public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);
    public static readonly Color TextDark = Color.FromArgb(15, 23, 42);
    public static readonly Color Border = Color.FromArgb(226, 232, 240);
    public static readonly Color InputBg = Color.FromArgb(248, 250, 252);

    public record NavItem(string Text, EventHandler Click);

    public static void BuildModernDashboard(
        Form form,
        string dashboardTitle,
        string welcomeName,
        IEnumerable<NavItem> navItems,
        Action onLogout)
    {
        form.WindowState = FormWindowState.Maximized;
        form.BackColor = Background;
        form.Font = new Font("Segoe UI", 9F);

        var topBar = new Panel
        {
            Dock = DockStyle.Top,
            Height = 64,
            BackColor = Card,
            Padding = new Padding(24, 0, 24, 0)
        };
        topBar.Paint += (_, e) =>
        {
            using var pen = new Pen(Border);
            e.Graphics.DrawLine(pen, 0, topBar.Height - 1, topBar.Width, topBar.Height - 1);
        };

        var lblPage = new Label
        {
            Text = dashboardTitle,
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = TextDark,
            AutoSize = true,
            Location = new Point(24, 18)
        };

        var lblUser = new Label
        {
            Text = $"Signed in as {welcomeName}",
            Font = new Font("Segoe UI", 9F),
            ForeColor = TextMuted,
            AutoSize = true,
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };
        lblUser.Location = new Point(topBar.Width - 280, 22);

        var btnLogout = CreatePrimaryButton("Logout", 100);
        btnLogout.BackColor = Sidebar;
        btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnLogout.Location = new Point(topBar.Width - 120, 14);
        btnLogout.Click += (_, _) => onLogout();

        topBar.Controls.Add(lblPage);
        topBar.Controls.Add(lblUser);
        topBar.Controls.Add(btnLogout);
        topBar.Resize += (_, _) =>
        {
            lblUser.Location = new Point(topBar.Width - 320, 22);
            btnLogout.Location = new Point(topBar.Width - 120, 14);
        };

        var sidebar = new Panel
        {
            Dock = DockStyle.Left,
            Width = 260,
            BackColor = Sidebar,
            Padding = new Padding(16, 24, 16, 16)
        };

        var brand = new Label
        {
            Text = "Restaurant ERP",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 13F, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(8, 8)
        };
        var brandSub = new Label
        {
            Text = "Management System",
            ForeColor = Color.FromArgb(148, 163, 184),
            Font = new Font("Segoe UI", 8.5F),
            AutoSize = true,
            Location = new Point(10, 32)
        };

        sidebar.Controls.Add(brand);
        sidebar.Controls.Add(brandSub);

        var y = 72;
        foreach (var item in navItems)
        {
            var btn = CreateSidebarButton(item.Text, y);
            btn.Click += item.Click;
            sidebar.Controls.Add(btn);
            y += 48;
        }

        var content = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Background,
            Padding = new Padding(32)
        };

        var hero = new Panel
        {
            Dock = DockStyle.Top,
            Height = 140,
            BackColor = Card,
            Padding = new Padding(28)
        };
        hero.Paint += (_, e) => DrawCardShadow(e.Graphics, hero.ClientRectangle);

        var lblWelcome = new Label
        {
            Text = "Welcome back",
            Font = new Font("Segoe UI", 22F, FontStyle.Bold),
            ForeColor = TextDark,
            AutoSize = true,
            Location = new Point(28, 24)
        };
        var lblHint = new Label
        {
            Text = "Select a module from the sidebar to get started.",
            Font = new Font("Segoe UI", 10F),
            ForeColor = TextMuted,
            AutoSize = true,
            Location = new Point(30, 68)
        };
        hero.Controls.Add(lblWelcome);
        hero.Controls.Add(lblHint);

        content.Controls.Add(hero);
        form.Controls.Add(content);
        form.Controls.Add(sidebar);
        form.Controls.Add(topBar);
    }

    public static Panel CreateStatCard(string value, string label)
    {
        var card = new Panel
        {
            Size = new Size(148, 92),
            Margin = new Padding(0, 0, 12, 0),
            BackColor = Color.FromArgb(40, 60, 54),
            Padding = new Padding(14, 12, 14, 12)
        };
        card.Paint += (_, e) =>
        {
            using var pen = new Pen(Color.FromArgb(60, 90, 80));
            e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            AutoSize = true
        };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        layout.Controls.Add(new Label
        {
            Text = value,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 6)
        }, 0, 0);

        layout.Controls.Add(new Label
        {
            Text = label,
            ForeColor = Color.FromArgb(148, 163, 184),
            Font = new Font("Segoe UI", 9F),
            AutoSize = true,
            MaximumSize = new Size(120, 0)
        }, 0, 1);

        card.Controls.Add(layout);
        return card;
    }

    public static TextBox CreateModernTextBox(int width = 320)
    {
        return new TextBox
        {
            Width = width,
            Height = 32,
            Font = new Font("Segoe UI", 10F),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = InputBg,
            Margin = new Padding(0)
        };
    }

    public static ComboBox CreateModernCombo(int width = 320)
    {
        return new ComboBox
        {
            Width = width,
            Height = 32,
            Font = new Font("Segoe UI", 10F),
            FlatStyle = FlatStyle.Flat,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Margin = new Padding(0)
        };
    }

    public static Label CreateFormLabel(string text)
    {
        return new Label
        {
            Text = text,
            AutoSize = true,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = TextDark
        };
    }

    public static Button CreatePrimaryButton(string text, int width = 320)
    {
        var btn = new Button
        {
            Text = text,
            Width = width,
            Height = 44,
            FlatStyle = FlatStyle.Flat,
            BackColor = Primary,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.FlatAppearance.MouseOverBackColor = PrimaryHover;
        return btn;
    }

    public static Button CreateSidebarButton(string text, int top)
    {
        var btn = new Button
        {
            Text = "   " + text,
            Width = 220,
            Height = 40,
            Location = new Point(8, top),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(30, 41, 59),
            ForeColor = Color.FromArgb(226, 232, 240),
            Font = new Font("Segoe UI", 10F),
            TextAlign = ContentAlignment.MiddleLeft,
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.FlatAppearance.MouseOverBackColor = Primary;
        return btn;
    }

    public static Panel CreateHeader(string title, string subtitle)
    {
        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 72,
            BackColor = Card
        };
        header.Paint += (_, e) =>
        {
            using var pen = new Pen(Border);
            e.Graphics.DrawLine(pen, 0, header.Height - 1, header.Width, header.Height - 1);
        };

        header.Controls.Add(new Label
        {
            Text = title,
            ForeColor = TextDark,
            Font = new Font("Segoe UI", 15F, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(24, 14)
        });
        header.Controls.Add(new Label
        {
            Text = subtitle,
            ForeColor = TextMuted,
            Font = new Font("Segoe UI", 9.5F),
            AutoSize = true,
            Location = new Point(26, 42)
        });
        return header;
    }

    public static Button CreateActionButton(string text, Color backColor, int width = 110)
    {
        var btn = new Button
        {
            Text = text,
            Width = width,
            Height = 36,
            FlatStyle = FlatStyle.Flat,
            BackColor = backColor,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        return btn;
    }

    public static void StyleDataGridView(DataGridView grid)
    {
        grid.BackgroundColor = Card;
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.GridColor = Border;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Background;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = TextDark;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        grid.ColumnHeadersHeight = 40;
        grid.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
        grid.DefaultCellStyle.BackColor = Card;
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 237, 213);
        grid.DefaultCellStyle.SelectionForeColor = TextDark;
        grid.AlternatingRowsDefaultCellStyle.BackColor = InputBg;
        grid.RowHeadersVisible = false;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.RowTemplate.Height = 36;
        grid.MultiSelect = false;
        grid.StandardTab = true;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
    }

    public static Label CreateFieldLabel(string text, int x, int y)
    {
        return new Label
        {
            Text = text,
            Location = new Point(x, y),
            AutoSize = true,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = TextDark
        };
    }

    public static TextBox CreateTextBox(int x, int y, int width = 200)
    {
        var tb = CreateModernTextBox(width);
        tb.Location = new Point(x, y + 20);
        return tb;
    }

    public static string RoleFromDisplay(string display) => display switch
    {
        "Admin" => "Admin",
        "Cashier" => "Cashier",
        "Kitchen Staff" => "Kitchen",
        _ => display
    };

    public static string RoleToDisplay(string role) => role.ToLower() switch
    {
        "admin" => "Admin",
        "cashier" => "Cashier",
        "kitchen" => "Kitchen Staff",
        _ => role
    };

    private static void DrawCardShadow(Graphics g, Rectangle bounds)
    {
        using var pen = new Pen(Border);
        g.DrawRectangle(pen, 0, 0, bounds.Width - 1, bounds.Height - 1);
    }
}
