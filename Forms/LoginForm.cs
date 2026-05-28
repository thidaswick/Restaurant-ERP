using RestaurantERP.Helpers;

namespace RestaurantERP.Forms;

public class LoginForm : Form
{
    private readonly TextBox _txtUsername = UiHelper.CreateModernTextBox(360);
    private readonly TextBox _txtPassword = UiHelper.CreateModernTextBox(360);
    private readonly ComboBox _cmbRole = UiHelper.CreateModernCombo(360);

    public LoginForm()
    {
        Text = "Login — Restaurant ERP System";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        MinimumSize = new Size(1024, 640);
        ClientSize = new Size(1100, 680);
        BackColor = UiHelper.Card;
        Font = new Font("Segoe UI", 9F);
        AutoScaleMode = AutoScaleMode.Dpi;

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Margin = new Padding(0),
            Padding = new Padding(0)
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 500F));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

        root.Controls.Add(BuildHeroPanel(), 0, 0);
        root.Controls.Add(BuildLoginPanel(), 1, 0);
        Controls.Add(root);
    }

    private Panel BuildHeroPanel()
    {
        var hero = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = UiHelper.BrandDark,
            Padding = new Padding(40, 36, 32, 28)
        };

        hero.Paint += (_, e) =>
        {
            using var brush = new SolidBrush(UiHelper.BrandDarkSoft);
            e.Graphics.FillRectangle(brush, 0, hero.Height / 2, hero.Width, hero.Height / 2);
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5
        };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        // Brand block — stacked vertically (no overlap)
        var brandBlock = new TableLayoutPanel
        {
            AutoSize = true,
            Dock = DockStyle.Top,
            ColumnCount = 1,
            RowCount = 2,
            Margin = new Padding(0, 0, 0, 20)
        };
        brandBlock.Controls.Add(new Label
        {
            Text = "Restaurant ERP",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 22F, FontStyle.Bold),
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 6)
        }, 0, 0);
        brandBlock.Controls.Add(new Label
        {
            Text = "Management System",
            ForeColor = Color.FromArgb(167, 243, 208),
            Font = new Font("Segoe UI", 10F),
            AutoSize = true
        }, 0, 1);

        var headlineBlock = new TableLayoutPanel
        {
            AutoSize = true,
            ColumnCount = 1,
            RowCount = 2,
            Margin = new Padding(0, 0, 0, 16)
        };
        headlineBlock.Controls.Add(new Label
        {
            Text = "Run your kitchen",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 26F, FontStyle.Bold),
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 4)
        }, 0, 0);
        headlineBlock.Controls.Add(new Label
        {
            Text = "like a pro.",
            ForeColor = UiHelper.Primary,
            Font = new Font("Segoe UI", 26F, FontStyle.Bold),
            AutoSize = true
        }, 0, 1);

        var desc = new Label
        {
            Text = "Menu, orders, billing, inventory and reports — all in one beautifully designed workspace.",
            ForeColor = Color.FromArgb(203, 213, 225),
            Font = new Font("Segoe UI", 11F),
            AutoSize = true,
            MaximumSize = new Size(420, 0),
            Margin = new Padding(0, 0, 0, 24),
            Dock = DockStyle.Top
        };

        var statsRow = new FlowLayoutPanel
        {
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Margin = new Padding(0, 8, 0, 0)
        };

        try
        {
            var orderCount = AppServices.ReportService.GetTotalOrdersToday();
            var revenue = AppServices.ReportService.GetTotalRevenueToday();
            statsRow.Controls.Add(UiHelper.CreateStatCard($"{orderCount}+", "Orders / day"));
            statsRow.Controls.Add(UiHelper.CreateStatCard(revenue > 0 ? $"${revenue:F0}" : "$18K", "Avg revenue"));
            statsRow.Controls.Add(UiHelper.CreateStatCard("99%", "Uptime"));
        }
        catch
        {
            statsRow.Controls.Add(UiHelper.CreateStatCard("240+", "Orders / day"));
            statsRow.Controls.Add(UiHelper.CreateStatCard("$18K", "Avg revenue"));
            statsRow.Controls.Add(UiHelper.CreateStatCard("99%", "Uptime"));
        }

        var footer = new Label
        {
            Text = "© 2026 Restaurant ERP. All rights reserved.",
            ForeColor = Color.FromArgb(100, 116, 139),
            Font = new Font("Segoe UI", 8.5F),
            AutoSize = true,
            Margin = new Padding(0, 16, 0, 0),
            Dock = DockStyle.Bottom
        };

        layout.Controls.Add(brandBlock, 0, 0);
        layout.Controls.Add(headlineBlock, 0, 1);
        layout.Controls.Add(desc, 0, 2);
        layout.Controls.Add(statsRow, 0, 3);
        layout.Controls.Add(footer, 0, 4);

        hero.Controls.Add(layout);
        return hero;
    }

    private Panel BuildLoginPanel()
    {
        var panel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = UiHelper.Card,
            Padding = new Padding(48, 40, 48, 32)
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 12,
            AutoSize = false
        };

        for (var i = 0; i < 11; i++)
        {
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        }
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var brand = new Label
        {
            Text = "Restaurant ERP",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = UiHelper.TextDark,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 2)
        };
        var brandSub = new Label
        {
            Text = "Management System",
            Font = new Font("Segoe UI", 9F),
            ForeColor = UiHelper.TextMuted,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 20)
        };
        var welcome = new Label
        {
            Text = "Welcome back",
            Font = new Font("Segoe UI", 24F, FontStyle.Bold),
            ForeColor = UiHelper.TextDark,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 6)
        };
        var sub = new Label
        {
            Text = "Sign in to access your dashboard.",
            Font = new Font("Segoe UI", 10F),
            ForeColor = UiHelper.TextMuted,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 24)
        };

        _txtUsername.Dock = DockStyle.Top;
        _txtUsername.Margin = new Padding(0, 0, 0, 16);
        _txtPassword.Dock = DockStyle.Top;
        _txtPassword.UseSystemPasswordChar = true;
        _txtPassword.Margin = new Padding(0, 0, 0, 16);
        _cmbRole.Dock = DockStyle.Top;
        _cmbRole.Items.AddRange(new object[] { "Admin", "Cashier", "Kitchen Staff" });
        _cmbRole.SelectedIndex = 0;
        _cmbRole.Margin = new Padding(0, 0, 0, 20);

        var btnLogin = UiHelper.CreatePrimaryButton("Sign in", 360);
        btnLogin.Name = "btnSignIn";
        btnLogin.Dock = DockStyle.Top;
        btnLogin.Margin = new Padding(0, 0, 0, 24);
        btnLogin.Click += BtnLogin_Click;

        var demoTitle = new Label
        {
            Text = "Demo accounts",
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = UiHelper.TextMuted,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 8)
        };

        var demoPanel = new Panel
        {
            Height = 108,
            Dock = DockStyle.Top,
            BackColor = UiHelper.InputBg,
            Padding = new Padding(14, 10, 14, 10),
            Margin = new Padding(0, 0, 0, 8)
        };
        demoPanel.Paint += (_, e) =>
        {
            using var pen = new Pen(UiHelper.Border);
            e.Graphics.DrawRectangle(pen, 0, 0, demoPanel.Width - 1, demoPanel.Height - 1);
        };

        var demoLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
        demoLayout.Controls.Add(CreateDemoLink("Admin", "admin / admin123", () => FillDemo("admin", "admin123", "Admin")), 0, 0);
        demoLayout.Controls.Add(CreateDemoLink("Cashier", "cashier / cash123", () => FillDemo("cashier", "cash123", "Cashier")), 0, 1);
        demoLayout.Controls.Add(CreateDemoLink("Kitchen", "kitchen / kitchen123", () => FillDemo("kitchen", "kitchen123", "Kitchen Staff")), 0, 2);
        demoPanel.Controls.Add(demoLayout);

        layout.Controls.Add(brand, 0, 0);
        layout.Controls.Add(brandSub, 0, 1);
        layout.Controls.Add(welcome, 0, 2);
        layout.Controls.Add(sub, 0, 3);
        layout.Controls.Add(MakeFieldGroup("Username", _txtUsername), 0, 4);
        layout.Controls.Add(MakeFieldGroup("Password", _txtPassword), 0, 5);
        layout.Controls.Add(MakeFieldGroup("Role", _cmbRole), 0, 6);
        layout.Controls.Add(btnLogin, 0, 7);
        layout.Controls.Add(demoTitle, 0, 8);
        layout.Controls.Add(demoPanel, 0, 9);

        panel.Controls.Add(layout);
        AcceptButton = btnLogin;
        return panel;
    }

    private static Panel MakeFieldGroup(string labelText, Control input)
    {
        var group = new TableLayoutPanel
        {
            AutoSize = true,
            ColumnCount = 1,
            RowCount = 2,
            Dock = DockStyle.Top,
            Margin = new Padding(0, 0, 0, 4)
        };
        group.Controls.Add(UiHelper.CreateFormLabel(labelText), 0, 0);
        group.Controls.Add(input, 0, 1);
        return group;
    }

    private static Label CreateDemoLink(string role, string creds, Action onClick)
    {
        var lbl = new Label
        {
            Text = $"{role}    {creds}",
            Font = new Font("Segoe UI", 9F),
            ForeColor = UiHelper.TextDark,
            AutoSize = true,
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 4, 0, 4)
        };
        lbl.Click += (_, _) => onClick();
        return lbl;
    }

    private void FillDemo(string user, string pass, string role)
    {
        _txtUsername.Text = user;
        _txtPassword.Text = pass;
        _cmbRole.SelectedItem = role;
    }

    private void BtnLogin_Click(object? sender, EventArgs e)
    {
        try
        {
            var username = _txtUsername.Text.Trim();
            var password = _txtPassword.Text.Trim();
            var selectedRole = UiHelper.RoleFromDisplay(_cmbRole.SelectedItem?.ToString() ?? "");

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter username and password.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var user = AppServices.UserService.Authenticate(username, password);
            if (user == null)
            {
                MessageBox.Show("Invalid username or password.", "Login Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!user.Role.Equals(selectedRole, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    $"This account is registered as {UiHelper.RoleToDisplay(user.Role)}.\nPlease select the correct role.",
                    "Role Mismatch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            AppServices.CurrentUser = user;
            Hide();

            Form? dashboard = user.Role.ToLower() switch
            {
                "admin" => new AdminDashboardForm(),
                "cashier" => new CashierDashboardForm(),
                "kitchen" => new KitchenDashboardForm(),
                _ => null
            };

            if (dashboard == null)
            {
                MessageBox.Show("Unknown user role.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Show();
                return;
            }

            dashboard.FormClosed += (_, _) =>
            {
                AppServices.CurrentUser = null;
                _txtPassword.Clear();
                Show();
            };
            dashboard.Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Login error: {ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
