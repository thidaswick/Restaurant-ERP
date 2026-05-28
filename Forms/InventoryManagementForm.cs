using RestaurantERP.Helpers;
using RestaurantERP.Models;

namespace RestaurantERP.Forms;

public class InventoryManagementForm : Form
{
    private readonly TextBox _txtId = UiHelper.CreateTextBox(20, 50, 140);
    private readonly TextBox _txtName = UiHelper.CreateTextBox(180, 50, 180);
    private readonly TextBox _txtQty = UiHelper.CreateTextBox(380, 50, 120);
    private readonly TextBox _txtUnit = UiHelper.CreateTextBox(520, 50, 100);
    private readonly TextBox _txtReorder = UiHelper.CreateTextBox(20, 110, 140);
    private readonly DataGridView _grid = new();
    private readonly CheckBox _chkLowStockOnly = new() { Text = "Show low stock only", Location = new Point(180, 128), AutoSize = true };

    public InventoryManagementForm()
    {
        Text = "Inventory Management";
        Size = new Size(1000, 620);
        BackColor = UiHelper.Background;
        Controls.Add(UiHelper.CreateHeader("Inventory Management", "Track stock levels and reorder points"));

        var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(15, 85, 15, 15) };
        var formPanel = new Panel { Dock = DockStyle.Top, Height = 190, BackColor = UiHelper.Card };

        formPanel.Controls.AddRange(new Control[]
        {
            UiHelper.CreateFieldLabel("Stock ID", 20, 30), _txtId,
            UiHelper.CreateFieldLabel("Item Name", 180, 30), _txtName,
            UiHelper.CreateFieldLabel("Quantity", 380, 30), _txtQty,
            UiHelper.CreateFieldLabel("Unit", 520, 30), _txtUnit,
            UiHelper.CreateFieldLabel("Reorder Level", 20, 90), _txtReorder,
            _chkLowStockOnly
        });

        var btnAdd = UiHelper.CreateActionButton("Add", Color.SeaGreen); btnAdd.Location = new Point(20, 155);
        var btnUpdate = UiHelper.CreateActionButton("Update", Color.SteelBlue); btnUpdate.Location = new Point(140, 155);
        var btnDelete = UiHelper.CreateActionButton("Delete", UiHelper.Primary); btnDelete.Location = new Point(260, 155);
        var btnRefresh = UiHelper.CreateActionButton("Refresh", UiHelper.Accent, 100); btnRefresh.ForeColor = Color.Black; btnRefresh.Location = new Point(380, 155);
        var btnClose = UiHelper.CreateActionButton("Close", Color.DimGray); btnClose.Location = new Point(500, 155);

        btnAdd.Click += (_, _) => SaveItem(false);
        btnUpdate.Click += (_, _) => SaveItem(true);
        btnDelete.Click += (_, _) => DeleteItem();
        btnRefresh.Click += (_, _) => LoadGrid();
        btnClose.Click += (_, _) => Close();
        _chkLowStockOnly.CheckedChanged += (_, _) => LoadGrid();

        formPanel.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnRefresh, btnClose });

        _grid.Dock = DockStyle.Fill;
        UiHelper.StyleDataGridView(_grid);
        _grid.CellClick += (_, e) =>
        {
            if (e.RowIndex < 0) return;
            var row = _grid.Rows[e.RowIndex];
            _txtId.Text = row.Cells["StockId"].Value?.ToString() ?? "";
            _txtName.Text = row.Cells["ItemName"].Value?.ToString() ?? "";
            _txtQty.Text = row.Cells["Quantity"].Value?.ToString() ?? "";
            _txtUnit.Text = row.Cells["Unit"].Value?.ToString() ?? "";
            _txtReorder.Text = row.Cells["ReorderLevel"].Value?.ToString() ?? "";
        };

        panel.Controls.Add(_grid);
        panel.Controls.Add(formPanel);
        Controls.Add(panel);
        LoadGrid();
    }

    private void LoadGrid()
    {
        try
        {
            var items = _chkLowStockOnly.Checked
                ? AppServices.InventoryService.GetLowStockItems()
                : AppServices.InventoryService.GetAll();

            _grid.DataSource = items.Select(i => new
            {
                i.StockId, i.ItemName, i.Quantity, i.Unit, i.ReorderLevel
            }).ToList();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SaveItem(bool isUpdate)
    {
        try
        {
            if (!decimal.TryParse(_txtQty.Text.Trim(), out var qty) || !decimal.TryParse(_txtReorder.Text.Trim(), out var reorder))
            {
                MessageBox.Show("Enter valid quantity and reorder level.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var item = new InventoryItem
            {
                StockId = _txtId.Text.Trim(),
                ItemName = _txtName.Text.Trim(),
                Quantity = qty,
                Unit = _txtUnit.Text.Trim(),
                ReorderLevel = reorder
            };

            if (string.IsNullOrWhiteSpace(item.StockId) || string.IsNullOrWhiteSpace(item.ItemName))
            {
                MessageBox.Show("Stock ID and Item Name are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var ok = isUpdate ? AppServices.InventoryService.Update(item) : AppServices.InventoryService.Add(item);
            MessageBox.Show(ok ? "Saved successfully." : "Save failed.", "Inventory", MessageBoxButtons.OK,
                ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (ok) { ClearForm(); LoadGrid(); }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DeleteItem()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(_txtId.Text)) return;
            if (MessageBox.Show("Delete this stock item?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            var ok = AppServices.InventoryService.Delete(_txtId.Text.Trim());
            MessageBox.Show(ok ? "Deleted." : "Not found.", "Inventory", MessageBoxButtons.OK);
            if (ok) { ClearForm(); LoadGrid(); }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ClearForm()
    {
        _txtId.Clear(); _txtName.Clear(); _txtQty.Clear(); _txtUnit.Clear(); _txtReorder.Clear();
    }
}
