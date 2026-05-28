using RestaurantERP.Helpers;
using RestaurantERP.Models;

namespace RestaurantERP.Services;

public class BillingService
{
    private const string FileName = "bills.txt";
    private readonly FileHandler _fileHandler;
    private readonly MenuService _menuService;

    public BillingService(FileHandler fileHandler, MenuService menuService)
    {
        _fileHandler = fileHandler;
        _menuService = menuService;
        _fileHandler.EnsureFileExists(FileName);
    }

    public Bill GenerateBill(Order order)
    {
        var billLines = new List<string>();

        foreach (var orderItem in order.Items)
        {
            var menuItem = _menuService.GetById(orderItem.ItemId);
            if (menuItem == null)
            {
                continue;
            }

            var subTotal = menuItem.Price * orderItem.Quantity;
            billLines.Add($"{menuItem.ItemName} x {orderItem.Quantity} x {menuItem.Price} = {subTotal}");
        }

        var bill = new Bill
        {
            BillId = $"B{DateTime.Now:yyyyMMddHHmmss}",
            OrderId = order.OrderId,
            Date = DateTime.Now,
            BillDetails = string.Join(";", billLines),
            TotalAmount = order.TotalAmount
        };

        SaveBill(bill);
        return bill;
    }

    public List<Bill> GetAllBills()
    {
        return _fileHandler.ReadAllLines(FileName)
            .Select(Bill.FromFileString)
            .Where(bill => bill != null)
            .Cast<Bill>()
            .ToList();
    }

    private void SaveBill(Bill bill)
    {
        _fileHandler.AppendLine(FileName, bill.ToFileString());
    }
}
