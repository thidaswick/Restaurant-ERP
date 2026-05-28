using RestaurantERP.Helpers;
using RestaurantERP.Models;

namespace RestaurantERP.Forms;

public class SupplierManagementForm : Form
{
    private readonly TextBox _txtId = UiHelper.CreateTextBox(20, 50, 120);
    private readonly TextBox _txtName = UiHelper.CreateTextBox(160, 50, 180);
    private readonly TextBox _txtContact = UiHelper.CreateTextBox(360, 50, 140);
    private readonly TextBox _txtEmail = UiHelper.CreateTextBox(520, 50, 180);
    private readonly TextBox _txtAddress = UiHelper.CreateTextBox(20, 110, 680);
    private readonly DataGridView _grid = new();

    public SupplierManagementForm()
    {
        Text = "Supplier Management";
        Size = new Size(1000, 620);
        BackColor = UiHelper.Background;
        Controls.Add(UiHelper.CreateHeader("Supplier Management", "Manage supplier contacts"));

        var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(15, 85, 15, 15) };
        var formPanel = new Panel { Dock = DockStyle.Top, Height = 190, BackColor = UiHelper.Card };

        formPanel.Controls.AddRange(new Control[]
        {
            UiHelper.CreateFieldLabel("Supplier ID", 20, 30), _txtId,
            UiHelper.CreateFieldLabel("Supplier Name", 160, 30), _txtName,
            UiHelper.CreateFieldLabel("Contact", 360, 30), _txtContact,
            UiHelper.CreateFieldLabel("Email", 520, 30), _txtEmail,
            UiHelper.CreateFieldLabel("Address", 20, 90), _txtAddress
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
            _txtId.Text = r.Cells["SupplierId"].Value?.ToString() ?? "";
            _txtName.Text = r.Cells["SupplierName"].Value?.ToString() ?? "";
            _txtContact.Text = r.Cells["ContactNumber"].Value?.ToString() ?? "";
            _txtEmail.Text = r.Cells["Email"].Value?.ToString() ?? "";
            _txtAddress.Text = r.Cells["Address"].Value?.ToString() ?? "";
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
            _grid.DataSource = AppServices.SupplierService.GetAll().Select(s => new
            {
                s.SupplierId, s.SupplierName, s.ContactNumber, s.Email, s.Address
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
        _txtId.Clear(); _txtName.Clear(); _txtContact.Clear(); _txtEmail.Clear(); _txtAddress.Clear();
    }
}
