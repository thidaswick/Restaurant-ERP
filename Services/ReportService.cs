using RestaurantERP.Models;

namespace RestaurantERP.Services;

public class ReportService
{
    private readonly OrderService _orderService;
    private readonly MenuService _menuService;
    private readonly InventoryService _inventoryService;

    public ReportService(OrderService orderService, MenuService menuService, InventoryService inventoryService)
    {
        _orderService = orderService;
        _menuService = menuService;
        _inventoryService = inventoryService;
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
}
