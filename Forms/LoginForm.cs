using RestaurantERP.Helpers;

namespace RestaurantERP.Forms;

public class LoginForm : Form
{
    private readonly TextBox _txtUsername = new();
    private readonly TextBox _txtPassword = new();
    private readonly Label _lblRole = new();

    public LoginForm()
    {
        Text = "Restaurant ERP - Login";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        ClientSize = new Size(480, 420);
        BackColor = UiHelper.Background;

        var card = new Panel
        {
            Size = new Size(400, 340),
            Location = new Point(40, 30),
            BackColor = UiHelper.Card,
            BorderStyle = BorderStyle.FixedSingle
        };

        var title = new Label
        {
            Text = "Restaurant ERP System",
            Font = new Font("Segoe UI", 18F, FontStyle.Bold),
            ForeColor = UiHelper.Primary,
            AutoSize = true,
            Location = new Point(55, 25)
        };

        var subtitle = new Label
        {
            Text = "Sign in to continue",
            Font = new Font("Segoe UI", 10F),
            ForeColor = Color.Gray,
            AutoSize = true,
            Location = new Point(130, 58)
        };

        var lblUser = UiHelper.CreateFieldLabel("Username", 50, 90);
        _txtUsername.Location = new Point(50, 112);
        _txtUsername.Width = 300;

        var lblPass = UiHelper.CreateFieldLabel("Password", 50, 150);
        _txtPassword.Location = new Point(50, 172);
        _txtPassword.Width = 300;
        _txtPassword.UseSystemPasswordChar = true;

        _lblRole.Text = "Role: (detected after login)";
        _lblRole.Location = new Point(50, 210);
        _lblRole.AutoSize = true;
        _lblRole.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
        _lblRole.ForeColor = UiHelper.Sidebar;

        var btnLogin = UiHelper.CreateActionButton("Login", UiHelper.Primary, 300);
        btnLogin.Location = new Point(50, 250);
        btnLogin.Height = 42;
        btnLogin.Click += BtnLogin_Click;

        card.Controls.AddRange(new Control[]
        {
            title, subtitle, lblUser, _txtUsername, lblPass, _txtPassword, _lblRole, btnLogin
        });

        Controls.Add(card);
        AcceptButton = btnLogin;
    }

    private void BtnLogin_Click(object? sender, EventArgs e)
    {
        try
        {
            var username = _txtUsername.Text.Trim();
            var password = _txtPassword.Text.Trim();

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

            AppServices.CurrentUser = user;
            _lblRole.Text = $"Role: {user.Role}";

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
