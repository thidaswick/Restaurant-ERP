using RestaurantERP.Models;
using RestaurantERP.Services;

namespace RestaurantERP.Helpers;

/// <summary>
/// Shared services and logged-in user for all forms.
/// </summary>
public static class AppServices
{
    public static UserService UserService { get; private set; } = null!;
    public static MenuService MenuService { get; private set; } = null!;
    public static OrderService OrderService { get; private set; } = null!;
    public static BillingService BillingService { get; private set; } = null!;
    public static InventoryService InventoryService { get; private set; } = null!;
    public static SupplierService SupplierService { get; private set; } = null!;
    public static EmployeeService EmployeeService { get; private set; } = null!;
    public static ReportService ReportService { get; private set; } = null!;
    public static ExcelReportService ExcelReportService { get; private set; } = null!;

    public static User? CurrentUser { get; set; }

    public static void Initialize()
    {
        var fileHandler = new FileHandler();
        MenuService = new MenuService(fileHandler);
        UserService = new UserService(fileHandler);
        InventoryService = new InventoryService(fileHandler);
        SupplierService = new SupplierService(fileHandler);
        EmployeeService = new EmployeeService(fileHandler);
        OrderService = new OrderService(fileHandler, MenuService);
        BillingService = new BillingService(fileHandler, MenuService);
        ReportService = new ReportService(OrderService, MenuService, InventoryService, EmployeeService);
        ExcelReportService = new ExcelReportService();
    }
}
