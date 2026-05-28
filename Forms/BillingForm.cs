using RestaurantERP.Helpers;

namespace RestaurantERP.Forms;

public class BillingForm : Form
{
    private readonly ComboBox _cmbOrders = new() { Width = 320, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly RichTextBox _txtBill = new()
    {
        Dock = DockStyle.Fill,
        Font = new Font("Consolas", 10F),
        ReadOnly = true,
        BackColor = Color.White,
        BorderStyle = BorderStyle.FixedSingle
    };
    private string _suggestedFileName = "Bill.txt";

    public BillingForm()
    {
        Text = "Billing";
        Size = new Size(760, 620);
        MinimumSize = new Size(760, 620);
        StartPosition = FormStartPosition.CenterParent;
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = UiHelper.Background;
        Controls.Add(UiHelper.CreateHeader("Generate Bill", "Create and save bills for orders"));

        var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16, 92, 16, 16), BackColor = UiHelper.Card };

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3
        };
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var toolbar = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 4,
            Margin = new Padding(0, 0, 0, 10)
        };
        toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        var selectGroup = new TableLayoutPanel
        {
            ColumnCount = 1,
            RowCount = 2,
            AutoSize = true,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 12, 0)
        };
        selectGroup.Controls.Add(new Label
        {
            Text = "Select Order",
            AutoSize = true,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = UiHelper.TextDark,
            Margin = new Padding(0, 0, 0, 4)
        }, 0, 0);
        selectGroup.Controls.Add(_cmbOrders, 0, 1);

        var btnGenerate = UiHelper.CreateActionButton("Generate Bill", UiHelper.Primary, 140);
        var btnDownload = UiHelper.CreateActionButton("Download Bill", Color.SteelBlue, 140);
        var btnClose = UiHelper.CreateActionButton("Close", Color.DimGray);

        btnGenerate.Click += (_, _) => Generate();
        btnDownload.Click += (_, _) => DownloadBill();
        btnClose.Click += (_, _) => Close();

        toolbar.Controls.Add(selectGroup, 0, 0);
        toolbar.Controls.Add(btnGenerate, 1, 0);
        toolbar.Controls.Add(btnDownload, 2, 0);
        toolbar.SetCellPosition(btnGenerate, new TableLayoutPanelCellPosition(1, 0));
        toolbar.SetCellPosition(btnDownload, new TableLayoutPanelCellPosition(2, 0));
        btnGenerate.Margin = new Padding(0, 22, 10, 0);
        btnDownload.Margin = new Padding(0, 22, 0, 0);

        var billContainer = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 0, 0, 0) };
        billContainer.Controls.Add(_txtBill);

        var footer = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(0, 10, 0, 0)
        };
        footer.Controls.Add(btnClose);

        root.Controls.Add(toolbar, 0, 0);
        root.Controls.Add(billContainer, 0, 1);
        root.Controls.Add(footer, 0, 2);

        panel.Controls.Add(root);
        Controls.Add(panel);

        LoadOrders();
    }

    private void LoadOrders()
    {
        try
        {
            var orders = AppServices.OrderService.GetAll();
            _cmbOrders.DataSource = orders;
            _cmbOrders.DisplayMember = "OrderId";
            _cmbOrders.ValueMember = "OrderId";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading orders: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void Generate()
    {
        try
        {
            if (_cmbOrders.SelectedItem is not Models.Order order)
            {
                MessageBox.Show("Select an order.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var bill = AppServices.BillingService.GenerateBill(order);
            var lines = new List<string>
            {
                "========================================",
                "         RESTAURANT ERP - BILL",
                "========================================",
                $"Bill ID      : {bill.BillId}",
                $"Order ID     : {bill.OrderId}",
                $"Customer     : {order.CustomerName}",
                $"Date         : {bill.Date:yyyy-MM-dd HH:mm:ss}",
                "----------------------------------------",
                "Items:"
            };

            foreach (var detail in bill.BillDetails.Split(';', StringSplitOptions.RemoveEmptyEntries))
            {
                lines.Add($"  {detail}");
            }

            lines.Add("----------------------------------------");
            lines.Add($"TOTAL AMOUNT : {bill.TotalAmount:F2}");
            lines.Add("========================================");
            lines.Add("Thank you for dining with us!");

            _txtBill.Text = string.Join(Environment.NewLine, lines);
            _suggestedFileName = $"Bill_{bill.OrderId}_{bill.Date:yyyyMMdd_HHmmss}.txt";

            MessageBox.Show("Bill generated and saved to bills.txt.", "Billing",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DownloadBill()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(_txtBill.Text))
            {
                MessageBox.Show("Generate a bill before downloading.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Title = "Download Bill",
                Filter = "Text File (*.txt)|*.txt|All Files (*.*)|*.*",
                FileName = _suggestedFileName,
                DefaultExt = "txt",
                AddExtension = true
            };

            if (dialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            File.WriteAllText(dialog.FileName, _txtBill.Text);
            MessageBox.Show("Bill downloaded successfully.", "Billing",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Download failed: {ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
