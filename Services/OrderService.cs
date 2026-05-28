using RestaurantERP.Helpers;
using RestaurantERP.Models;

namespace RestaurantERP.Services;

public class OrderService
{
    private const string FileName = "orders.txt";
    private readonly FileHandler _fileHandler;
    private readonly MenuService _menuService;

    public OrderService(FileHandler fileHandler, MenuService menuService)
    {
        _fileHandler = fileHandler;
        _menuService = menuService;
        _fileHandler.EnsureFileExists(FileName);
    }

    public List<Order> GetAll()
    {
        return _fileHandler.ReadAllLines(FileName)
            .Select(Order.FromFileString)
            .Where(order => order != null)
            .Cast<Order>()
            .ToList();
    }

    public Order? GetById(string orderId)
    {
        return GetAll().FirstOrDefault(x => x.OrderId.Equals(orderId, StringComparison.OrdinalIgnoreCase));
    }

    public bool CreateOrder(Order order)
    {
        var orders = GetAll();
        if (orders.Any(x => x.OrderId.Equals(order.OrderId, StringComparison.OrdinalIgnoreCase)))
        {
            return false;
        }

        foreach (var item in order.Items)
        {
            var menuItem = _menuService.GetById(item.ItemId);
            if (menuItem == null || !menuItem.Availability)
            {
                return false;
            }

            item.UnitPrice = menuItem.Price;
        }

        order.TotalAmount = order.Items.Sum(i => i.SubTotal);
        order.Date = DateTime.Now;
        order.OrderStatus = "Pending";

        orders.Add(order);
        SaveAll(orders);
        return true;
    }

    public bool UpdateStatus(string orderId, string newStatus)
    {
        var validStatuses = new[] { "Pending", "Preparing", "Completed", "Cancelled" };
        if (!validStatuses.Contains(newStatus))
        {
            return false;
        }

        var orders = GetAll();
        var order = orders.FirstOrDefault(x => x.OrderId.Equals(orderId, StringComparison.OrdinalIgnoreCase));
        if (order == null)
        {
            return false;
        }

        order.OrderStatus = newStatus;
        SaveAll(orders);
        return true;
    }

    public List<Order> GetByStatus(string status)
    {
        return GetAll().Where(x => x.OrderStatus.Equals(status, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    private void SaveAll(IEnumerable<Order> orders)
    {
        _fileHandler.WriteAllLines(FileName, orders.Select(x => x.ToFileString()));
    }
}
