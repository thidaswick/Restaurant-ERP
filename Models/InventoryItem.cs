namespace RestaurantERP.Models;

public class InventoryItem
{
    public string StockId { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;
    public decimal ReorderLevel { get; set; }

    public string ToFileString()
    {
        return $"{StockId}|{ItemName}|{Quantity}|{Unit}|{ReorderLevel}";
    }

    public static InventoryItem? FromFileString(string line)
    {
        var parts = line.Split('|');
        if (parts.Length != 5
            || !decimal.TryParse(parts[2], out var quantity)
            || !decimal.TryParse(parts[4], out var reorderLevel))
        {
            return null;
        }

        return new InventoryItem
        {
            StockId = parts[0],
            ItemName = parts[1],
            Quantity = quantity,
            Unit = parts[3],
            ReorderLevel = reorderLevel
        };
    }
}
