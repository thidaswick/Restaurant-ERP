using RestaurantERP.Helpers;
using RestaurantERP.Models;

namespace RestaurantERP.Forms;

public class InventoryManagementForm : Form
{
    private readonly TextBox _txtId = UiHelper.CreateModernTextBox();
    private readonly TextBox _txtName = UiHelper.CreateModernTextBox();
    private readonly TextBox _txtQty = UiHelper.CreateModernTextBox();
    private readonly TextBox _txtUnit = UiHelper.CreateModernTextBox();
    private readonly TextBox _txtReorder = UiHelper.CreateModernTextBox();
    private readonly CheckBox _chkLowStockOnly = new() { Text = "Show low stock only", AutoSize = true, Margin = new Padding(6, 28, 0, 0) };
    private readonly DataGridView _grid;

    public InventoryManagementForm()
    {
        var fields = new TableLayoutPanel
        {
            ColumnCount = 4,
            RowCount = 2,
            AutoSize = true
        };
        for (var i = 0; i < 4; i++)
        {
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        }
        fields.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        fields.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        fields.Controls.Add(ManagementFormLayout.CreateFieldGroup("Stock ID", _txtId), 0, 0);
        fields.Controls.Add(ManagementFormLayout.CreateFieldGroup("Item Name", _txtName), 1, 0);
        fields.Controls.Add(ManagementFormLayout.CreateFieldGroup("Quantity", _txtQty), 2, 0);
        fields.Controls.Add(ManagementFormLayout.CreateFieldGroup("Unit", _txtUnit), 3, 0);
        fields.Controls.Add(ManagementFormLayout.CreateFieldGroup("Reorder Level", _txtReorder), 0, 1);
        fields.Controls.Add(_chkLowStockOnly, 1, 1);
        fields.SetColumnSpan(_chkLowStockOnly, 2);

        var btnAdd = UiHelper.CreateActionButton("Add", Color.SeaGreen);
        var btnUpdate = UiHelper.CreateActionButton("Update", Color.SteelBlue);
        var btnDelete = UiHelper.CreateActionButton("Delete", UiHelper.Primary);
        var btnRefresh = UiHelper.CreateActionButton("Refresh", UiHelper.Accent, 100);
        btnRefresh.ForeColor = Color.Black;
        var btnClose = UiHelper.CreateActionButton("Close", Color.DimGray);

        btnAdd.Click += (_, _) => SaveItem(false);
        btnUpdate.Click += (_, _) => SaveItem(true);
        btnDelete.Click += (_, _) => DeleteItem();
        btnRefresh.Click += (_, _) => LoadGrid();
        btnClose.Click += (_, _) => Close();
        _chkLowStockOnly.CheckedChanged += (_, _) => LoadGrid();

        ManagementFormLayout.Initialize(
            this,
            "Inventory Management",
            "Track stock levels and reorder points",
            fields,
            new[] { btnAdd, btnUpdate, btnDelete, btnRefresh, btnClose },
            out _grid);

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

        LoadGrid();
    }

    private void LoadGrid()
    {
        try
        {
            var items = _chkLowStockOnly.Checked
                ? AppServices.InventoryService.GetLowStockItems()
                : AppServices.InventoryService.GetAll();

            ManagementFormLayout.BindGrid(_grid, items.Select(i => new
            {
                i.StockId, i.ItemName, i.Quantity, i.Unit, i.ReorderLevel
            }).ToList());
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
        _txtId.Clear();
        _txtName.Clear();
        _txtQty.Clear();
        _txtUnit.Clear();
        _txtReorder.Clear();
    }
}
