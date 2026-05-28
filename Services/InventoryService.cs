using RestaurantERP.Helpers;
using RestaurantERP.Models;

namespace RestaurantERP.Services;

public class InventoryService
{
    private const string FileName = "inventory.txt";
    private readonly FileHandler _fileHandler;

    public InventoryService(FileHandler fileHandler)
    {
        _fileHandler = fileHandler;
        _fileHandler.EnsureFileExists(FileName, new[]
        {
            "I001|Rice|50|Kg|20",
            "I002|Chicken|30|Kg|10",
            "I003|Coffee Powder|5|Kg|3"
        });
    }

    public List<InventoryItem> GetAll()
    {
        return _fileHandler.ReadAllLines(FileName)
            .Select(InventoryItem.FromFileString)
            .Where(item => item != null)
            .Cast<InventoryItem>()
            .ToList();
    }

    public List<InventoryItem> GetLowStockItems()
    {
        return GetAll().Where(x => x.Quantity <= x.ReorderLevel).ToList();
    }

    public bool Add(InventoryItem item)
    {
        var items = GetAll();
        if (items.Any(x => x.StockId.Equals(item.StockId, StringComparison.OrdinalIgnoreCase)))
        {
            return false;
        }

        items.Add(item);
        SaveAll(items);
        return true;
    }

    public bool Update(InventoryItem item)
    {
        var items = GetAll();
        var existing = items.FirstOrDefault(x => x.StockId.Equals(item.StockId, StringComparison.OrdinalIgnoreCase));
        if (existing == null)
        {
            return false;
        }

        existing.ItemName = item.ItemName;
        existing.Quantity = item.Quantity;
        existing.Unit = item.Unit;
        existing.ReorderLevel = item.ReorderLevel;
        SaveAll(items);
        return true;
    }

    public bool Delete(string id)
    {
        var items = GetAll();
        var removed = items.RemoveAll(x => x.StockId.Equals(id, StringComparison.OrdinalIgnoreCase));
        if (removed == 0)
        {
            return false;
        }

        SaveAll(items);
        return true;
    }

    private void SaveAll(IEnumerable<InventoryItem> items)
    {
        _fileHandler.WriteAllLines(FileName, items.Select(x => x.ToFileString()));
    }
}
