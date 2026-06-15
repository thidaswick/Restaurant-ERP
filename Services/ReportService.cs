using RestaurantERP.Models;

namespace RestaurantERP.Services;

public class ReportService
{
    private readonly OrderService _orderService;
    private readonly MenuService _menuService;
    private readonly InventoryService _inventoryService;
    private readonly EmployeeService _employeeService;

    public ReportService(
        OrderService orderService,
        MenuService menuService,
        InventoryService inventoryService,
        EmployeeService employeeService)
    {
        _orderService = orderService;
        _menuService = menuService;
        _inventoryService = inventoryService;
        _employeeService = employeeService;
    }

    public List<Order> GetTodayOrders()
    {
        return _orderService.GetAll()
            .Where(o => o.Date.Date == DateTime.Today)
            .ToList();
    }

    public int GetTotalOrdersToday()
    {
        return GetTodayOrders().Count;
    }

    public decimal GetTotalRevenueToday()
    {
        return GetTodayOrders().Sum(x => x.TotalAmount);
    }

    public int GetAvailableMenuItemCount()
    {
        return _menuService.GetAvailableItems().Count;
    }

    public List<InventoryItem> GetLowStockItems()
    {
        return _inventoryService.GetLowStockItems();
    }

    public int GetTotalOrderCount() => _orderService.GetAll().Count;

    public decimal GetTotalRevenue() => _orderService.GetAll().Sum(x => x.TotalAmount);

    public int GetMenuItemCount() => _menuService.GetAll().Count;

    public int GetEmployeeCount() => _employeeService.GetAll().Count;

    public int GetPendingOrderCount() => _orderService.GetByStatus("Pending").Count;

    /// <summary>Daily revenue for the last 7 days (oldest to newest).</summary>
    public decimal[] GetLast7DaysRevenue()
    {
        var result = new decimal[7];
        for (var i = 6; i >= 0; i--)
        {
            var day = DateTime.Today.AddDays(-i);
            result[6 - i] = _orderService.GetAll()
                .Where(o => o.Date.Date == day)
                .Sum(o => o.TotalAmount);
        }
        return result;
    }

    /// <summary>Monthly order and revenue summary for the last N months.</summary>
    public List<MonthlySummary> GetMonthlySummaries(int monthCount = 6)
    {
        var orders = _orderService.GetAll();
        var summaries = new List<MonthlySummary>();

        for (var i = monthCount - 1; i >= 0; i--)
        {
            var monthDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-i);
            var monthOrders = orders
                .Where(o => o.Date.Year == monthDate.Year && o.Date.Month == monthDate.Month)
                .ToList();

            summaries.Add(new MonthlySummary
            {
                Year = monthDate.Year,
                Month = monthDate.Month,
                Label = monthDate.ToString("MMM yyyy"),
                OrderCount = monthOrders.Count,
                Revenue = monthOrders.Sum(o => o.TotalAmount)
            });
        }

        return summaries;
    }

    /// <summary>Order counts grouped by status (for pie chart).</summary>
    public Dictionary<string, int> GetOrderStatusBreakdown()
    {
        return _orderService.GetAll()
            .GroupBy(o => o.OrderStatus)
            .ToDictionary(g => g.Key, g => g.Count());
    }

    /// <summary>Revenue by menu category from order line items.</summary>
    public Dictionary<string, decimal> GetCategoryRevenueBreakdown()
    {
        var result = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

        foreach (var order in _orderService.GetAll())
        {
            foreach (var item in order.Items)
            {
                var menu = _menuService.GetById(item.ItemId);
                if (menu == null)
                {
                    continue;
                }

                var category = string.IsNullOrWhiteSpace(menu.Category) ? "Other" : menu.Category;
                var amount = menu.Price * item.Quantity;
                result[category] = result.TryGetValue(category, out var existing)
                    ? existing + amount
                    : amount;
            }
        }

        return result;
    }
}
