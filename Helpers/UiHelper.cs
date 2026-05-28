namespace RestaurantERP.Helpers;

/// <summary>
/// Common colors and UI styling for restaurant-themed forms.
/// </summary>
public static class UiHelper
{
    public static readonly Color Primary = Color.FromArgb(192, 57, 43);
    public static readonly Color PrimaryDark = Color.FromArgb(142, 41, 31);
    public static readonly Color Sidebar = Color.FromArgb(44, 62, 80);
    public static readonly Color Accent = Color.FromArgb(241, 196, 15);
    public static readonly Color Background = Color.FromArgb(245, 246, 250);
    public static readonly Color Card = Color.White;

    public static Panel CreateHeader(string title, string subtitle)
    {
        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 72,
            BackColor = Primary
        };

        var lblTitle = new Label
        {
            Text = title,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(20, 12)
        };

        var lblSub = new Label
        {
            Text = subtitle,
            ForeColor = Color.FromArgb(255, 230, 220),
            Font = new Font("Segoe UI", 10F),
            AutoSize = true,
            Location = new Point(22, 42)
        };

        header.Controls.Add(lblTitle);
        header.Controls.Add(lblSub);
        return header;
    }

    public static Panel CreateSidebar()
    {
        return new Panel
        {
            Dock = DockStyle.Left,
            Width = 220,
            BackColor = Sidebar,
            Padding = new Padding(10)
        };
    }

    public static Button CreateNavButton(string text, int top)
    {
        var btn = new Button
        {
            Text = text,
            Width = 190,
            Height = 42,
            Location = new Point(10, top),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(52, 73, 94),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            Cursor = Cursors.Hand,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(12, 0, 0, 0)
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.FlatAppearance.MouseOverBackColor = Primary;
        return btn;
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
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Sidebar;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        grid.ColumnHeadersHeight = 36;
        grid.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 224, 178);
        grid.DefaultCellStyle.SelectionForeColor = Color.Black;
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 252);
        grid.RowHeadersVisible = false;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
    }

    public static Label CreateFieldLabel(string text, int x, int y)
    {
        return new Label
        {
            Text = text,
            Location = new Point(x, y),
            AutoSize = true,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = Color.FromArgb(52, 73, 94)
        };
    }

    public static TextBox CreateTextBox(int x, int y, int width = 200)
    {
        return new TextBox
        {
            Location = new Point(x, y + 20),
            Width = width,
            Font = new Font("Segoe UI", 10F)
        };
    }
}
