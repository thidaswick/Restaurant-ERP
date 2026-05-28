using RestaurantERP.Helpers;
using RestaurantERP.Models;

namespace RestaurantERP.Forms;

public class SupplierManagementForm : Form
{
    private readonly TextBox _txtId = UiHelper.CreateModernTextBox();
    private readonly TextBox _txtName = UiHelper.CreateModernTextBox();
    private readonly TextBox _txtContact = UiHelper.CreateModernTextBox();
    private readonly TextBox _txtEmail = UiHelper.CreateModernTextBox();
    private readonly TextBox _txtAddress = UiHelper.CreateModernTextBox();
    private readonly DataGridView _grid;

    public SupplierManagementForm()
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

        fields.Controls.Add(ManagementFormLayout.CreateFieldGroup("Supplier ID", _txtId), 0, 0);
        fields.Controls.Add(ManagementFormLayout.CreateFieldGroup("Supplier Name", _txtName), 1, 0);
        fields.Controls.Add(ManagementFormLayout.CreateFieldGroup("Contact Number", _txtContact), 2, 0);
        fields.Controls.Add(ManagementFormLayout.CreateFieldGroup("Email", _txtEmail), 3, 0);

        var addressGroup = ManagementFormLayout.CreateFieldGroup("Address", _txtAddress);
        fields.Controls.Add(addressGroup, 0, 1);
        fields.SetColumnSpan(addressGroup, 4);

        var btnAdd = UiHelper.CreateActionButton("Add", Color.SeaGreen);
        var btnUpdate = UiHelper.CreateActionButton("Update", Color.SteelBlue);
        var btnDelete = UiHelper.CreateActionButton("Delete", UiHelper.Primary);
        var btnClose = UiHelper.CreateActionButton("Close", Color.DimGray);

        btnAdd.Click += (_, _) => Save(false);
        btnUpdate.Click += (_, _) => Save(true);
        btnDelete.Click += (_, _) => Delete();
        btnClose.Click += (_, _) => Close();

        ManagementFormLayout.Initialize(
            this,
            "Supplier Management",
            "Manage supplier contacts",
            fields,
            new[] { btnAdd, btnUpdate, btnDelete, btnClose },
            out _grid);

        _grid.CellClick += (_, e) =>
        {
            if (e.RowIndex < 0) return;
            var r = _grid.Rows[e.RowIndex];
            _txtId.Text = r.Cells["SupplierId"].Value?.ToString() ?? "";
            _txtName.Text = r.Cells["SupplierName"].Value?.ToString() ?? "";
            _txtContact.Text = r.Cells["ContactNumber"].Value?.ToString() ?? "";
            _txtEmail.Text = r.Cells["Email"].Value?.ToString() ?? "";
            _txtAddress.Text = r.Cells["Address"].Value?.ToString() ?? "";
        };

        LoadGrid();
    }

    private void LoadGrid()
    {
        try
        {
            ManagementFormLayout.BindGrid(_grid, AppServices.SupplierService.GetAll().Select(s => new
            {
                s.SupplierId, s.SupplierName, s.ContactNumber, s.Email, s.Address
            }).ToList());
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void Save(bool isUpdate)
    {
        try
        {
            var s = new Supplier
            {
                SupplierId = _txtId.Text.Trim(),
                SupplierName = _txtName.Text.Trim(),
                ContactNumber = _txtContact.Text.Trim(),
                Email = _txtEmail.Text.Trim(),
                Address = _txtAddress.Text.Trim()
            };
            if (string.IsNullOrWhiteSpace(s.SupplierId) || string.IsNullOrWhiteSpace(s.SupplierName))
            {
                MessageBox.Show("Supplier ID and Name are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var ok = isUpdate ? AppServices.SupplierService.Update(s) : AppServices.SupplierService.Add(s);
            MessageBox.Show(ok ? "Saved." : "Save failed.", "Supplier", MessageBoxButtons.OK);
            if (ok) { Clear(); LoadGrid(); }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void Delete()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(_txtId.Text)) return;
            if (MessageBox.Show("Delete supplier?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            if (AppServices.SupplierService.Delete(_txtId.Text.Trim())) { Clear(); LoadGrid(); }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void Clear()
    {
        _txtId.Clear();
        _txtName.Clear();
        _txtContact.Clear();
        _txtEmail.Clear();
        _txtAddress.Clear();
    }
}
