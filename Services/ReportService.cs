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
}
