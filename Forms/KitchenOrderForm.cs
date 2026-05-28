using RestaurantERP.Helpers;

namespace RestaurantERP.Forms;

public class KitchenOrderForm : Form
{
    private readonly DataGridView _grid = new();
    private readonly ComboBox _cmbStatus = new()
    {
        Location = new Point(20, 70),
        Width = 200,
        DropDownStyle = ComboBoxStyle.DropDownList
    };

    public KitchenOrderForm()
    {
        Text = "Kitchen Orders";
        Size = new Size(900, 580);
        BackColor = UiHelper.Background;
        Controls.Add(UiHelper.CreateHeader("Kitchen Orders", "View pending orders and update status"));

        _cmbStatus.Items.AddRange(new object[] { "Pending", "Preparing", "Completed", "Cancelled" });
        _cmbStatus.SelectedIndex = 0;

        var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(15, 85, 15, 15) };
        var top = new Panel { Dock = DockStyle.Top, Height = 50, BackColor = UiHelper.Card };

        var btnRefresh = UiHelper.CreateActionButton("Refresh", UiHelper.Accent, 100);
        btnRefresh.ForeColor = Color.Black;
        btnRefresh.Location = new Point(240, 12);
        var btnUpdate = UiHelper.CreateActionButton("Update Status", UiHelper.Primary, 140);
        btnUpdate.Location = new Point(360, 12);
        var btnClose = UiHelper.CreateActionButton("Close", Color.DimGray);
        btnClose.Location = new Point(520, 12);

        top.Controls.Add(UiHelper.CreateFieldLabel("New Status", 20, -8));
        top.Controls.Add(_cmbStatus);
        top.Controls.AddRange(new Control[] { btnRefresh, btnUpdate, btnClose });

        btnRefresh.Click += (_, _) => LoadGrid();
        btnUpdate.Click += (_, _) => UpdateStatus();
        btnClose.Click += (_, _) => Close();

        _grid.Dock = DockStyle.Fill;
        UiHelper.StyleDataGridView(_grid);

        panel.Controls.Add(_grid);
        panel.Controls.Add(top);
        Controls.Add(panel);

        LoadGrid();
    }

    private void LoadGrid()
    {
        try
        {
            var orders = AppServices.OrderService.GetByStatus("Pending");
            _grid.DataSource = orders.Select(o => new
            {
                o.OrderId,
                o.CustomerName,
                Date = o.Date.ToString("yyyy-MM-dd HH:mm"),
                Items = string.Join(", ", o.Items.Select(i => $"{i.ItemId} x{i.Quantity}")),
                o.TotalAmount,
                o.OrderStatus
            }).ToList();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void UpdateStatus()
    {
        try
        {
            if (_grid.CurrentRow == null)
            {
                MessageBox.Show("Select an order from the grid.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var orderId = _grid.CurrentRow.Cells["OrderId"].Value?.ToString();
            var status = _cmbStatus.SelectedItem?.ToString() ?? "";

            if (string.IsNullOrWhiteSpace(orderId) || string.IsNullOrWhiteSpace(status))
            {
                return;
            }

            if (!AppServices.OrderService.UpdateStatus(orderId, status))
            {
                MessageBox.Show("Failed to update status.", "Kitchen", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show($"Order {orderId} updated to {status}.", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadGrid();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
