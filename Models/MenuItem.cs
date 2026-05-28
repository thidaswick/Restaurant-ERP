namespace RestaurantERP.Models;

public class MenuItem
{
    public string ItemId { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public bool Availability { get; set; }

    public string ToFileString()
    {
        return $"{ItemId}|{ItemName}|{Category}|{Price}|{Availability}";
    }

    public static MenuItem? FromFileString(string line)
    {
        var parts = line.Split('|');
        if (parts.Length != 5 || !decimal.TryParse(parts[3], out var price) || !bool.TryParse(parts[4], out var available))
        {
            return null;
        }

        return new MenuItem
        {
            ItemId = parts[0],
            ItemName = parts[1],
            Category = parts[2],
            Price = price,
            Availability = available
        };
    }
}
