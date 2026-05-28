using RestaurantERP.Helpers;
using RestaurantERP.Models;

namespace RestaurantERP.Forms;

public class OrderManagementForm : Form
{
    private readonly TextBox _txtOrderId = UiHelper.CreateTextBox(20, 50, 120);
    private readonly TextBox _txtCustomer = UiHelper.CreateTextBox(160, 50, 200);
    private readonly ComboBox _cmbMenu = new() { Location = new Point(380, 70), Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly NumericUpDown _numQty = new() { Location = new Point(620, 70), Width = 80, Minimum = 1, Maximum = 100, Value = 1 };
    private readonly Label _lblTotal = new() { Text = "Cart Total: 0.00", Location = new Point(720, 70), AutoSize = true, Font = new Font("Segoe UI", 11F, FontStyle.Bold), ForeColor = UiHelper.Primary };
    private readonly DataGridView _gridCart = new();
    private readonly DataGridView _gridOrders = new();
    private readonly List<CartLine> _cart = new();

    private class CartLine
    {
        public string ItemId { get; set; } = "";
        public string ItemName { get; set; } = "";
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal SubTotal => Quantity * Price;
    }

    public OrderManagementForm()
    {
        Text = "Order Management";
        Size = new Size(1100, 700);
        BackColor = UiHelper.Background;
        Controls.Add(UiHelper.CreateHeader("Order Management", "Create orders and view order history"));

        var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(15, 85, 15, 15) };

        var top = new Panel { Dock = DockStyle.Top, Height = 120, BackColor = UiHelper.Card };
        top.Controls.AddRange(new Control[]
        {
            UiHelper.CreateFieldLabel("Order ID", 20, 30), _txtOrderId,
            UiHelper.CreateFieldLabel("Customer Name", 160, 30), _txtCustomer,
            UiHelper.CreateFieldLabel("Menu Item", 380, 30), _cmbMenu,
            new Label { Text = "Qty", Location = new Point(620, 50), AutoSize = true }, _numQty,
            _lblTotal
        });

        var btnAdd = UiHelper.CreateActionButton("Add to Cart", Color.SeaGreen, 130);
        btnAdd.Location = new Point(20, 95);
        var btnSave = UiHelper.CreateActionButton("Save Order", UiHelper.Primary, 130);
        btnSave.Location = new Point(160, 95);
        var btnClearCart = UiHelper.CreateActionButton("Clear Cart", Color.Gray);
        btnClearCart.Location = new Point(300, 95);
        var btnClose = UiHelper.CreateActionButton("Close", Color.DimGray);
        btnClose.Location = new Point(420, 95);

        btnAdd.Click += (_, _) => AddToCart();
        btnSave.Click += (_, _) => SaveOrder();
        btnClearCart.Click += (_, _) => { _cart.Clear(); RefreshCart(); };
        btnClose.Click += (_, _) => Close();

        top.Controls.AddRange(new Control[] { btnAdd, btnSave, btnClearCart, btnClose });

        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Horizontal,
            SplitterDistance = 220
        };

        _gridCart.Dock = DockStyle.Fill;
        UiHelper.StyleDataGridView(_gridCart);
        _gridCart.ReadOnly = true;

        _gridOrders.Dock = DockStyle.Fill;
        UiHelper.StyleDataGridView(_gridOrders);

        split.Panel1.Controls.Add(new Label { Text = "Current Cart", Dock = DockStyle.Top, Height = 24, Font = new Font("Segoe UI", 9F, FontStyle.Bold) });
        split.Panel1.Controls.Add(_gridCart);
        split.Panel2.Controls.Add(new Label { Text = "All Orders", Dock = DockStyle.Top, Height = 24, Font = new Font("Segoe UI", 9F, FontStyle.Bold) });
        split.Panel2.Controls.Add(_gridOrders);

        panel.Controls.Add(split);
        panel.Controls.Add(top);
        Controls.Add(panel);

        LoadMenuCombo();
        RefreshCart();
        LoadOrders();
    }

    private void LoadMenuCombo()
    {
        _cmbMenu.DataSource = AppServices.MenuService.GetAvailableItems();
        _cmbMenu.DisplayMember = "ItemName";
        _cmbMenu.ValueMember = "ItemId";
    }

    private void AddToCart()
    {
        try
        {
            if (_cmbMenu.SelectedItem is not MenuItem menu)
            {
                MessageBox.Show("Select a menu item.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var qty = (int)_numQty.Value;
            var existing = _cart.FirstOrDefault(c => c.ItemId == menu.ItemId);
            if (existing != null)
            {
                existing.Quantity += qty;
            }
            else
            {
                _cart.Add(new CartLine
                {
                    ItemId = menu.ItemId,
                    ItemName = menu.ItemName,
                    Quantity = qty,
                    Price = menu.Price
                });
            }

            RefreshCart();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void RefreshCart()
    {
        _gridCart.DataSource = _cart.Select(c => new
        {
            c.ItemId,
            c.ItemName,
            c.Quantity,
            c.Price,
            SubTotal = c.SubTotal
        }).ToList();

        var total = _cart.Sum(c => c.SubTotal);
        _lblTotal.Text = $"Cart Total: {total:F2}";
    }

    private void SaveOrder()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(_txtOrderId.Text) || string.IsNullOrWhiteSpace(_txtCustomer.Text))
            {
                MessageBox.Show("Order ID and Customer Name are required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!_cart.Any())
            {
                MessageBox.Show("Add at least one item to the cart.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var order = new Order
            {
                OrderId = _txtOrderId.Text.Trim(),
                CustomerName = _txtCustomer.Text.Trim(),
                Items = _cart.Select(c => new OrderItem { ItemId = c.ItemId, Quantity = c.Quantity }).ToList()
            };

            if (!AppServices.OrderService.CreateOrder(order))
            {
                MessageBox.Show("Failed to save order. Check duplicate Order ID or unavailable items.", "Order",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show($"Order saved. Total: {order.TotalAmount:F2}", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            _cart.Clear();
            _txtOrderId.Clear();
            _txtCustomer.Clear();
            RefreshCart();
            LoadOrders();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadOrders()
    {
        try
        {
            var rows = new List<object>();
            foreach (var order in AppServices.OrderService.GetAll())
            {
                foreach (var item in order.Items)
                {
                    var menu = AppServices.MenuService.GetById(item.ItemId);
                    rows.Add(new
                    {
                        order.OrderId,
                        order.CustomerName,
                        Date = order.Date.ToString("yyyy-MM-dd HH:mm"),
                        ItemId = item.ItemId,
                        ItemName = menu?.ItemName ?? "N/A",
                        item.Quantity,
                        Price = menu?.Price ?? 0,
                        order.TotalAmount,
                        order.OrderStatus
                    });
                }

                if (!order.Items.Any())
                {
                    rows.Add(new
                    {
                        order.OrderId,
                        order.CustomerName,
                        Date = order.Date.ToString("yyyy-MM-dd HH:mm"),
                        ItemId = "",
                        ItemName = "",
                        Quantity = 0,
                        Price = 0m,
                        order.TotalAmount,
                        order.OrderStatus
                    });
                }
            }

            _gridOrders.DataSource = rows;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
