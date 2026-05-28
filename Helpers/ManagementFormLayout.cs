namespace RestaurantERP.Helpers;

/// <summary>
/// Shared layout for Admin CRUD management forms (no overlapping labels).
/// </summary>
public static class ManagementFormLayout
{
    public static TableLayoutPanel CreateFieldGroup(string label, Control input)
    {
        var group = new TableLayoutPanel
        {
            ColumnCount = 1,
            RowCount = 2,
            Dock = DockStyle.Fill,
            AutoSize = true,
            Margin = new Padding(6, 4, 6, 4)
        };
        group.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        group.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var lbl = UiHelper.CreateFormLabel(label);
        lbl.Margin = new Padding(0, 0, 0, 4);
        input.Dock = DockStyle.Top;
        input.Margin = new Padding(0, 0, 0, 0);
        if (input is TextBox tb)
        {
            tb.Height = 32;
        }
        else if (input is ComboBox cb)
        {
            cb.Height = 32;
        }

        group.Controls.Add(lbl, 0, 0);
        group.Controls.Add(input, 0, 1);
        return group;
    }

    public static void Initialize(
        Form form,
        string title,
        string subtitle,
        TableLayoutPanel fieldsGrid,
        IEnumerable<Button> buttons,
        out DataGridView grid)
    {
        form.Text = title;
        form.Size = new Size(1050, 650);
        form.MinimumSize = new Size(920, 560);
        form.StartPosition = FormStartPosition.CenterParent;
        form.BackColor = UiHelper.Background;
        form.Font = new Font("Segoe UI", 9F);
        form.AutoScaleMode = AutoScaleMode.Dpi;

        form.Controls.Add(UiHelper.CreateHeader(title, subtitle));

        var container = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(16, 92, 16, 16)
        };

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3
        };
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var card = new Panel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            BackColor = UiHelper.Card,
            Padding = new Padding(16, 12, 16, 8)
        };
        card.Paint += (_, e) =>
        {
            using var pen = new Pen(UiHelper.Border);
            e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
        };

        fieldsGrid.Dock = DockStyle.Top;
        fieldsGrid.AutoSize = true;
        card.Controls.Add(fieldsGrid);

        var btnFlow = new FlowLayoutPanel
        {
            AutoSize = true,
            Dock = DockStyle.Top,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            Padding = new Padding(4, 10, 4, 10)
        };
        foreach (var btn in buttons)
        {
            btn.Margin = new Padding(0, 0, 10, 6);
            btnFlow.Controls.Add(btn);
        }

        grid = new DataGridView { Dock = DockStyle.Fill, Margin = new Padding(0, 8, 0, 0) };
        UiHelper.StyleDataGridView(grid);

        root.Controls.Add(card, 0, 0);
        root.Controls.Add(btnFlow, 0, 1);
        root.Controls.Add(grid, 0, 2);
        container.Controls.Add(root);
        form.Controls.Add(container);
    }

    public static void BindGrid(DataGridView grid, object dataSource)
    {
        grid.DataSource = dataSource;
        grid.ClearSelection();
        if (grid.Rows.Count > 0)
        {
            grid.CurrentCell = null;
        }
    }
}
