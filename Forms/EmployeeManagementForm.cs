using RestaurantERP.Helpers;
using RestaurantERP.Models;

namespace RestaurantERP.Forms;

public class EmployeeManagementForm : Form
{
    private readonly TextBox _txtId = UiHelper.CreateTextBox(20, 50, 120);
    private readonly TextBox _txtName = UiHelper.CreateTextBox(160, 50, 180);
    private readonly TextBox _txtRole = UiHelper.CreateTextBox(360, 50, 140);
    private readonly TextBox _txtContact = UiHelper.CreateTextBox(520, 50, 140);
    private readonly TextBox _txtSalary = UiHelper.CreateTextBox(20, 110, 120);
    private readonly DataGridView _grid = new();

    public EmployeeManagementForm()
    {
        Text = "Employee Management";
        Size = new Size(1000, 620);
        BackColor = UiHelper.Background;
        Controls.Add(UiHelper.CreateHeader("Employee Management", "Manage staff records"));

        var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(15, 85, 15, 15) };
        var formPanel = new Panel { Dock = DockStyle.Top, Height = 190, BackColor = UiHelper.Card };

        formPanel.Controls.AddRange(new Control[]
        {
            UiHelper.CreateFieldLabel("Employee ID", 20, 30), _txtId,
            UiHelper.CreateFieldLabel("Name", 160, 30), _txtName,
            UiHelper.CreateFieldLabel("Role", 360, 30), _txtRole,
            UiHelper.CreateFieldLabel("Contact", 520, 30), _txtContact,
            UiHelper.CreateFieldLabel("Salary", 20, 90), _txtSalary
        });

        var btnAdd = UiHelper.CreateActionButton("Add", Color.SeaGreen); btnAdd.Location = new Point(20, 155);
        var btnUpdate = UiHelper.CreateActionButton("Update", Color.SteelBlue); btnUpdate.Location = new Point(140, 155);
        var btnDelete = UiHelper.CreateActionButton("Delete", UiHelper.Primary); btnDelete.Location = new Point(260, 155);
        var btnClose = UiHelper.CreateActionButton("Close", Color.DimGray); btnClose.Location = new Point(380, 155);

        btnAdd.Click += (_, _) => Save(false);
        btnUpdate.Click += (_, _) => Save(true);
        btnDelete.Click += (_, _) => Delete();
        btnClose.Click += (_, _) => Close();

        formPanel.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClose });

        _grid.Dock = DockStyle.Fill;
        UiHelper.StyleDataGridView(_grid);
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

        panel.Controls.Add(_grid);
        panel.Controls.Add(formPanel);
        Controls.Add(panel);
        LoadGrid();
    }

    private void LoadGrid()
    {
        try
        {
            _grid.DataSource = AppServices.EmployeeService.GetAll().Select(e => new
            {
                e.EmployeeId, e.Name, e.Role, e.ContactNumber, e.Salary
            }).ToList();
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
        _txtId.Clear(); _txtName.Clear(); _txtRole.Clear(); _txtContact.Clear(); _txtSalary.Clear();
    }
}
