using RestaurantERP.Helpers;
using RestaurantERP.Models;

namespace RestaurantERP.Services;

public class MenuService
{
    private const string FileName = "menu.txt";
    private readonly FileHandler _fileHandler;

    public MenuService(FileHandler fileHandler)
    {
        _fileHandler = fileHandler;
        _fileHandler.EnsureFileExists(FileName, new[]
        {
            "M001|Veg Burger|Fast Food|120|True",
            "M002|Chicken Biryani|Main Course|250|True",
            "M003|Coffee|Beverage|80|True"
        });
    }

    public List<MenuItem> GetAll()
    {
        return _fileHandler.ReadAllLines(FileName)
            .Select(MenuItem.FromFileString)
            .Where(item => item != null)
            .Cast<MenuItem>()
            .ToList();
    }

    public MenuItem? GetById(string id)
    {
        return GetAll().FirstOrDefault(x => x.ItemId.Equals(id, StringComparison.OrdinalIgnoreCase));
    }

    public List<MenuItem> GetAvailableItems()
    {
        return GetAll().Where(x => x.Availability).ToList();
    }

    public bool Add(MenuItem item)
    {
        var items = GetAll();
        if (items.Any(x => x.ItemId.Equals(item.ItemId, StringComparison.OrdinalIgnoreCase)))
        {
            return false;
        }

        items.Add(item);
        SaveAll(items);
        return true;
    }

    public bool Update(MenuItem item)
    {
        var items = GetAll();
        var existing = items.FirstOrDefault(x => x.ItemId.Equals(item.ItemId, StringComparison.OrdinalIgnoreCase));
        if (existing == null)
        {
            return false;
        }

        existing.ItemName = item.ItemName;
        existing.Category = item.Category;
        existing.Price = item.Price;
        existing.Availability = item.Availability;
        SaveAll(items);
        return true;
    }

    public bool Delete(string id)
    {
        var items = GetAll();
        var removed = items.RemoveAll(x => x.ItemId.Equals(id, StringComparison.OrdinalIgnoreCase));
        if (removed == 0)
        {
            return false;
        }

        SaveAll(items);
        return true;
    }

    private void SaveAll(IEnumerable<MenuItem> items)
    {
        _fileHandler.WriteAllLines(FileName, items.Select(x => x.ToFileString()));
    }
}
