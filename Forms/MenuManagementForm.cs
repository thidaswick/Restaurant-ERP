using RestaurantERP.Helpers;
using RestaurantERP.Models;

namespace RestaurantERP.Forms;

public class MenuManagementForm : Form
{
    private readonly TextBox _txtId = UiHelper.CreateTextBox(20, 50, 160);
    private readonly TextBox _txtName = UiHelper.CreateTextBox(200, 50, 180);
    private readonly TextBox _txtCategory = UiHelper.CreateTextBox(400, 50, 160);
    private readonly TextBox _txtPrice = UiHelper.CreateTextBox(20, 110, 160);
    private readonly ComboBox _cmbAvailable = new() { Location = new Point(200, 130), Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox _txtSearch = UiHelper.CreateTextBox(400, 110, 200);
    private readonly DataGridView _grid = new();

    public MenuManagementForm()
    {
        Text = "Menu Management";
        Size = new Size(1000, 620);
        BackColor = UiHelper.Background;
        Controls.Add(UiHelper.CreateHeader("Menu Management", "Add, update, delete and search food items"));

        var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(15, 85, 15, 15) };
        var formPanel = new Panel { Dock = DockStyle.Top, Height = 200, BackColor = UiHelper.Card };

        _cmbAvailable.Items.AddRange(new object[] { "True", "False" });
        _cmbAvailable.SelectedIndex = 0;

        formPanel.Controls.AddRange(new Control[]
        {
            UiHelper.CreateFieldLabel("Item ID", 20, 30), _txtId,
            UiHelper.CreateFieldLabel("Item Name", 200, 30), _txtName,
            UiHelper.CreateFieldLabel("Category", 400, 30), _txtCategory,
            UiHelper.CreateFieldLabel("Price", 20, 90), _txtPrice,
            UiHelper.CreateFieldLabel("Availability", 200, 90), _cmbAvailable,
            UiHelper.CreateFieldLabel("Search by name", 400, 90), _txtSearch
        });

        var btnAdd = UiHelper.CreateActionButton("Add", Color.SeaGreen);
        btnAdd.Location = new Point(20, 165);
        var btnUpdate = UiHelper.CreateActionButton("Update", Color.SteelBlue);
        btnUpdate.Location = new Point(140, 165);
        var btnDelete = UiHelper.CreateActionButton("Delete", UiHelper.Primary);
        btnDelete.Location = new Point(260, 165);
        var btnSearch = UiHelper.CreateActionButton("Search", UiHelper.Accent, 100);
        btnSearch.ForeColor = Color.Black;
        btnSearch.Location = new Point(380, 165);
        var btnClear = UiHelper.CreateActionButton("Clear", Color.Gray);
        btnClear.Location = new Point(500, 165);
        var btnClose = UiHelper.CreateActionButton("Close", Color.DimGray);
        btnClose.Location = new Point(620, 165);

        btnAdd.Click += (_, _) => SaveItem(false);
        btnUpdate.Click += (_, _) => SaveItem(true);
        btnDelete.Click += (_, _) => DeleteItem();
        btnSearch.Click += (_, _) => LoadGrid(_txtSearch.Text.Trim());
        btnClear.Click += (_, _) => ClearForm();
        btnClose.Click += (_, _) => Close();

        formPanel.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnSearch, btnClear, btnClose });

        _grid.Dock = DockStyle.Fill;
        UiHelper.StyleDataGridView(_grid);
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

        panel.Controls.Add(_grid);
        panel.Controls.Add(formPanel);
        Controls.Add(panel);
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

            _grid.DataSource = items.Select(m => new
            {
                m.ItemId,
                m.ItemName,
                m.Category,
                m.Price,
                Availability = m.Availability.ToString()
            }).ToList();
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
        _txtId.Clear(); _txtName.Clear(); _txtCategory.Clear(); _txtPrice.Clear();
        _txtSearch.Clear(); _cmbAvailable.SelectedIndex = 0;
    }
}
