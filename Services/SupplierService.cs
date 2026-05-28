using RestaurantERP.Helpers;
using RestaurantERP.Models;

namespace RestaurantERP.Services;

public class SupplierService
{
    private const string FileName = "suppliers.txt";
    private readonly FileHandler _fileHandler;

    public SupplierService(FileHandler fileHandler)
    {
        _fileHandler = fileHandler;
        _fileHandler.EnsureFileExists(FileName, new[]
        {
            "S001|Fresh Farm Supplies|9876543210|freshfarm@example.com|City Market Road",
            "S002|Daily Dairy Supplier|9876501234|dailydairy@example.com|Milk Colony"
        });
    }

    public List<Supplier> GetAll()
    {
        return _fileHandler.ReadAllLines(FileName)
            .Select(Supplier.FromFileString)
            .Where(item => item != null)
            .Cast<Supplier>()
            .ToList();
    }

    public bool Add(Supplier item)
    {
        var items = GetAll();
        if (items.Any(x => x.SupplierId.Equals(item.SupplierId, StringComparison.OrdinalIgnoreCase)))
        {
            return false;
        }

        items.Add(item);
        SaveAll(items);
        return true;
    }

    public bool Update(Supplier item)
    {
        var items = GetAll();
        var existing = items.FirstOrDefault(x => x.SupplierId.Equals(item.SupplierId, StringComparison.OrdinalIgnoreCase));
        if (existing == null)
        {
            return false;
        }

        existing.SupplierName = item.SupplierName;
        existing.ContactNumber = item.ContactNumber;
        existing.Email = item.Email;
        existing.Address = item.Address;
        SaveAll(items);
        return true;
    }

    public bool Delete(string id)
    {
        var items = GetAll();
        var removed = items.RemoveAll(x => x.SupplierId.Equals(id, StringComparison.OrdinalIgnoreCase));
        if (removed == 0)
        {
            return false;
        }

        SaveAll(items);
        return true;
    }

    private void SaveAll(IEnumerable<Supplier> items)
    {
        _fileHandler.WriteAllLines(FileName, items.Select(x => x.ToFileString()));
    }
}
