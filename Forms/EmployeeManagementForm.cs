using RestaurantERP.Helpers;
using RestaurantERP.Models;

namespace RestaurantERP.Forms;

public class EmployeeManagementForm : Form
{
    private readonly TextBox _txtId = UiHelper.CreateModernTextBox();
    private readonly TextBox _txtName = UiHelper.CreateModernTextBox();
    private readonly TextBox _txtRole = UiHelper.CreateModernTextBox();
    private readonly TextBox _txtContact = UiHelper.CreateModernTextBox();
    private readonly TextBox _txtSalary = UiHelper.CreateModernTextBox();
    private readonly DataGridView _grid;

    public EmployeeManagementForm()
    {
        var fields = new TableLayoutPanel
        {
            ColumnCount = 5,
            RowCount = 1,
            AutoSize = true
        };
        for (var i = 0; i < 5; i++)
        {
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        }
        fields.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        fields.Controls.Add(ManagementFormLayout.CreateFieldGroup("Employee ID", _txtId), 0, 0);
        fields.Controls.Add(ManagementFormLayout.CreateFieldGroup("Name", _txtName), 1, 0);
        fields.Controls.Add(ManagementFormLayout.CreateFieldGroup("Role", _txtRole), 2, 0);
        fields.Controls.Add(ManagementFormLayout.CreateFieldGroup("Contact Number", _txtContact), 3, 0);
        fields.Controls.Add(ManagementFormLayout.CreateFieldGroup("Salary", _txtSalary), 4, 0);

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
            "Employee Management",
            "Manage staff records",
            fields,
            new[] { btnAdd, btnUpdate, btnDelete, btnClose },
            out _grid);

        _grid.CellClick += (_, e) =>
        {
            if (e.RowIndex < 0) return;
            var r = _grid.Rows[e.RowIndex];
            _txtId.Text = r.Cells["EmployeeId"].Value?.ToString() ?? "";
            _txtName.Text = r.Cells["Name"].Value?.ToString() ?? "";
            _txtRole.Text = r.Cells["Role"].Value?.ToString() ?? "";
            _txtContact.Text = r.Cells["ContactNumber"].Value?.ToString() ?? "";
            _txtSalary.Text = r.Cells["Salary"].Value?.ToString() ?? "";
        };

        LoadGrid();
    }

    private void LoadGrid()
    {
        try
        {
            ManagementFormLayout.BindGrid(_grid, AppServices.EmployeeService.GetAll().Select(e => new
            {
                e.EmployeeId, e.Name, e.Role, e.ContactNumber, e.Salary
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
            if (!decimal.TryParse(_txtSalary.Text.Trim(), out var salary))
            {
                MessageBox.Show("Enter valid salary.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var e = new Employee
            {
                EmployeeId = _txtId.Text.Trim(),
                Name = _txtName.Text.Trim(),
                Role = _txtRole.Text.Trim(),
                ContactNumber = _txtContact.Text.Trim(),
                Salary = salary
            };

            if (string.IsNullOrWhiteSpace(e.EmployeeId) || string.IsNullOrWhiteSpace(e.Name))
            {
                MessageBox.Show("Employee ID and Name are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var ok = isUpdate ? AppServices.EmployeeService.Update(e) : AppServices.EmployeeService.Add(e);
            MessageBox.Show(ok ? "Saved." : "Save failed.", "Employee", MessageBoxButtons.OK);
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
            if (MessageBox.Show("Delete employee?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            if (AppServices.EmployeeService.Delete(_txtId.Text.Trim())) { Clear(); LoadGrid(); }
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
        _txtRole.Clear();
        _txtContact.Clear();
        _txtSalary.Clear();
    }
}
