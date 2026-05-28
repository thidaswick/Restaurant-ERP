using RestaurantERP.Helpers;
using RestaurantERP.Models;

namespace RestaurantERP.Forms;

public class MenuManagementForm : Form
{
    private readonly TextBox _txtId = UiHelper.CreateModernTextBox();
    private readonly TextBox _txtName = UiHelper.CreateModernTextBox();
    private readonly TextBox _txtCategory = UiHelper.CreateModernTextBox();
    private readonly TextBox _txtPrice = UiHelper.CreateModernTextBox();
    private readonly ComboBox _cmbAvailable = UiHelper.CreateModernCombo();
    private readonly TextBox _txtSearch = UiHelper.CreateModernTextBox();
    private readonly DataGridView _grid;

    public MenuManagementForm()
    {
        _cmbAvailable.Items.AddRange(new object[] { "True", "False" });
        _cmbAvailable.SelectedIndex = 0;

        var fields = new TableLayoutPanel
        {
            ColumnCount = 3,
            RowCount = 2,
            AutoSize = true
        };
        for (var i = 0; i < 3; i++)
        {
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        }
        fields.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        fields.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        fields.Controls.Add(ManagementFormLayout.CreateFieldGroup("Item ID", _txtId), 0, 0);
        fields.Controls.Add(ManagementFormLayout.CreateFieldGroup("Item Name", _txtName), 1, 0);
        fields.Controls.Add(ManagementFormLayout.CreateFieldGroup("Category", _txtCategory), 2, 0);
        fields.Controls.Add(ManagementFormLayout.CreateFieldGroup("Price", _txtPrice), 0, 1);
        fields.Controls.Add(ManagementFormLayout.CreateFieldGroup("Availability", _cmbAvailable), 1, 1);
        fields.Controls.Add(ManagementFormLayout.CreateFieldGroup("Search by name", _txtSearch), 2, 1);

        var btnAdd = UiHelper.CreateActionButton("Add", Color.SeaGreen);
        var btnUpdate = UiHelper.CreateActionButton("Update", Color.SteelBlue);
        var btnDelete = UiHelper.CreateActionButton("Delete", UiHelper.Primary);
        var btnSearch = UiHelper.CreateActionButton("Search", UiHelper.Accent, 100);
        btnSearch.ForeColor = Color.Black;
        var btnClear = UiHelper.CreateActionButton("Clear", Color.Gray);
        var btnClose = UiHelper.CreateActionButton("Close", Color.DimGray);

        btnAdd.Click += (_, _) => SaveItem(false);
        btnUpdate.Click += (_, _) => SaveItem(true);
        btnDelete.Click += (_, _) => DeleteItem();
        btnSearch.Click += (_, _) => LoadGrid(_txtSearch.Text.Trim());
        btnClear.Click += (_, _) => ClearForm();
        btnClose.Click += (_, _) => Close();

        ManagementFormLayout.Initialize(
            this,
            "Menu Management",
            "Add, update, delete and search food items",
            fields,
            new[] { btnAdd, btnUpdate, btnDelete, btnSearch, btnClear, btnClose },
            out _grid);

        _grid.CellClick += (_, e) =>
        {
            if (e.RowIndex < 0) return;
            var row = _grid.Rows[e.RowIndex];
            _txtId.Text = row.Cells["ItemId"].Value?.ToString() ?? "";
            _txtName.Text = row.Cells["ItemName"].Value?.ToString() ?? "";
            _txtCategory.Text = row.Cells["Category"].Value?.ToString() ?? "";
            _txtPrice.Text = row.Cells["Price"].Value?.ToString() ?? "";
            _cmbAvailable.SelectedItem = row.Cells["Availability"].Value?.ToString() ?? "True";
        };

        LoadGrid();
    }

    private void LoadGrid(string? search = null)
    {
        try
        {
            var items = AppServices.MenuService.GetAll();
            if (!string.IsNullOrWhiteSpace(search))
            {
                items = items.Where(m => m.ItemName.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            ManagementFormLayout.BindGrid(_grid, items.Select(m => new
            {
                m.ItemId,
                m.ItemName,
                m.Category,
                m.Price,
                Availability = m.Availability.ToString()
            }).ToList());
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading menu: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SaveItem(bool isUpdate)
    {
        try
        {
            if (!decimal.TryParse(_txtPrice.Text.Trim(), out var price))
            {
                MessageBox.Show("Enter a valid price.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var item = new MenuItem
            {
                ItemId = _txtId.Text.Trim(),
                ItemName = _txtName.Text.Trim(),
                Category = _txtCategory.Text.Trim(),
                Price = price,
                Availability = _cmbAvailable.SelectedItem?.ToString() == "True"
            };

            if (string.IsNullOrWhiteSpace(item.ItemId) || string.IsNullOrWhiteSpace(item.ItemName))
            {
                MessageBox.Show("Item ID and Name are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var ok = isUpdate ? AppServices.MenuService.Update(item) : AppServices.MenuService.Add(item);
            MessageBox.Show(ok ? "Saved successfully." : "Save failed. Check duplicate ID or missing record.",
                "Menu", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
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
            if (string.IsNullOrWhiteSpace(_txtId.Text))
            {
                MessageBox.Show("Select or enter Item ID to delete.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Delete this menu item?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            var ok = AppServices.MenuService.Delete(_txtId.Text.Trim());
            MessageBox.Show(ok ? "Deleted." : "Item not found.", "Menu", MessageBoxButtons.OK,
                ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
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
        _txtCategory.Clear();
        _txtPrice.Clear();
        _txtSearch.Clear();
        _cmbAvailable.SelectedIndex = 0;
    }
}
