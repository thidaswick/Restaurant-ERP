namespace RestaurantERP.Models;

public class OrderItem
{
    public string ItemId { get; set; } = string.Empty;
    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal SubTotal => Quantity * UnitPrice;

    public string ToCompactString()
    {
        return $"{ItemId}:{Quantity}";
    }

    public static OrderItem? FromCompactString(string value)
    {
        var parts = value.Split(':');
        if (parts.Length != 2 || !int.TryParse(parts[1], out var quantity))
        {
            return null;
        }

        return new OrderItem
        {
            ItemId = parts[0],
            Quantity = quantity
        };
    }
}
