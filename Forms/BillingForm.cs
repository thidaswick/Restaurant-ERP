using RestaurantERP.Helpers;

namespace RestaurantERP.Forms;

public class BillingForm : Form
{
    private readonly ComboBox _cmbOrders = new() { Location = new Point(20, 70), Width = 320, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly RichTextBox _txtBill = new()
    {
        Location = new Point(20, 120),
        Size = new Size(640, 380),
        Font = new Font("Consolas", 10F),
        ReadOnly = true,
        BackColor = Color.White
    };

    public BillingForm()
    {
        Text = "Billing";
        Size = new Size(720, 580);
        BackColor = UiHelper.Background;
        Controls.Add(UiHelper.CreateHeader("Generate Bill", "Create and save bills for orders"));

        var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(15, 85, 15, 15), BackColor = UiHelper.Card };

        panel.Controls.Add(UiHelper.CreateFieldLabel("Select Order", 20, 30));
        panel.Controls.Add(_cmbOrders);
        panel.Controls.Add(_txtBill);

        var btnGenerate = UiHelper.CreateActionButton("Generate Bill", UiHelper.Primary, 140);
        btnGenerate.Location = new Point(360, 68);
        var btnClose = UiHelper.CreateActionButton("Close", Color.DimGray);
        btnClose.Location = new Point(520, 68);

        btnGenerate.Click += (_, _) => Generate();
        btnClose.Click += (_, _) => Close();

        panel.Controls.AddRange(new Control[] { btnGenerate, btnClose });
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

            MessageBox.Show("Bill generated and saved to bills.txt.", "Billing",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
