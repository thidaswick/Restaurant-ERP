using RestaurantERP.Helpers;
using RestaurantERP.Models;

namespace RestaurantERP.Forms;

public class OrderManagementForm : Form
{
    private readonly TextBox _txtOrderId = UiHelper.CreateModernTextBox();
    private readonly TextBox _txtCustomer = UiHelper.CreateModernTextBox();
    private readonly ComboBox _cmbMenu = UiHelper.CreateModernCombo();
    private readonly NumericUpDown _numQty = new()
    {
        Minimum = 1,
        Maximum = 100,
        Value = 1,
        Width = 90,
        Height = 32,
        Font = new Font("Segoe UI", 10F)
    };
    private readonly Label _lblTotal = new()
    {
        Text = "Cart Total: 0.00",
        AutoSize = true,
        Font = new Font("Segoe UI", 12F, FontStyle.Bold),
        ForeColor = UiHelper.Primary,
        Margin = new Padding(0, 30, 0, 0)
    };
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
        Size = new Size(1100, 760);
        MinimumSize = new Size(950, 640);
        StartPosition = FormStartPosition.CenterParent;
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = UiHelper.Background;
        Controls.Add(UiHelper.CreateHeader("Order Management", "Create orders and view order history"));

        var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16, 92, 16, 16) };

        var topCard = new Panel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            BackColor = UiHelper.Card,
            Padding = new Padding(16, 14, 16, 10)
        };
        topCard.Paint += (_, e) =>
        {
            using var pen = new Pen(UiHelper.Border);
            e.Graphics.DrawRectangle(pen, 0, 0, topCard.Width - 1, topCard.Height - 1);
        };

        var fields = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 5
        };
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));

        fields.Controls.Add(CreateFieldGroup("Order ID", _txtOrderId), 0, 0);
        fields.Controls.Add(CreateFieldGroup("Customer Name", _txtCustomer), 1, 0);
        fields.Controls.Add(CreateFieldGroup("Menu Item", _cmbMenu), 2, 0);
        fields.Controls.Add(CreateFieldGroup("Qty", _numQty), 3, 0);
        fields.Controls.Add(_lblTotal, 4, 0);

        var btnAdd = UiHelper.CreateActionButton("Add to Cart", Color.SeaGreen, 130);
        var btnSave = UiHelper.CreateActionButton("Save Order", UiHelper.Primary, 130);
        var btnClearCart = UiHelper.CreateActionButton("Clear Cart", Color.Gray);
        var btnClose = UiHelper.CreateActionButton("Close", Color.DimGray);

        btnAdd.Click += (_, _) => AddToCart();
        btnSave.Click += (_, _) => SaveOrder();
        btnClearCart.Click += (_, _) => { _cart.Clear(); RefreshCart(); };
        btnClose.Click += (_, _) => Close();

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            Padding = new Padding(0, 12, 0, 2)
        };
        buttons.Controls.AddRange(new Control[] { btnAdd, btnSave, btnClearCart, btnClose });

        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Horizontal,
            SplitterDistance = 240
        };

        _gridCart.Dock = DockStyle.Fill;
        UiHelper.StyleDataGridView(_gridCart);

        _gridOrders.Dock = DockStyle.Fill;
        UiHelper.StyleDataGridView(_gridOrders);

        split.Panel1.Controls.Add(new Label
        {
            Text = "Current Cart",
            Dock = DockStyle.Top,
            Height = 28,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            ForeColor = UiHelper.TextDark,
            Padding = new Padding(4, 4, 0, 0)
        });
        split.Panel1.Controls.Add(_gridCart);
        split.Panel2.Controls.Add(new Label
        {
            Text = "All Orders",
            Dock = DockStyle.Top,
            Height = 28,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            ForeColor = UiHelper.TextDark,
            Padding = new Padding(4, 4, 0, 0)
        });
        split.Panel2.Controls.Add(_gridOrders);

        topCard.Controls.Add(buttons);
        topCard.Controls.Add(fields);

        panel.Controls.Add(split);
        panel.Controls.Add(topCard);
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
        _gridCart.ClearSelection();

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
            _gridOrders.ClearSelection();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static Control CreateFieldGroup(string labelText, Control input)
    {
        var group = new TableLayoutPanel
        {
            ColumnCount = 1,
            RowCount = 2,
            Dock = DockStyle.Fill,
            AutoSize = true,
            Margin = new Padding(6, 0, 10, 0)
        };
        group.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        group.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var lbl = new Label
        {
            Text = labelText,
            AutoSize = true,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = UiHelper.TextDark,
            Margin = new Padding(0, 0, 0, 4)
        };
        input.Dock = DockStyle.Top;
        group.Controls.Add(lbl, 0, 0);
        group.Controls.Add(input, 0, 1);
        return group;
    }
}
