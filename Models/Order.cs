namespace RestaurantERP.Models;

public class Order
{
    public string OrderId { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public List<OrderItem> Items { get; set; } = new();
    public decimal TotalAmount { get; set; }
    public string OrderStatus { get; set; } = "Pending";

    public string ToFileString()
    {
        var itemText = string.Join(",", Items.Select(i => i.ToCompactString()));
        return $"{OrderId}|{CustomerName}|{Date:yyyy-MM-dd HH:mm:ss}|{itemText}|{TotalAmount}|{OrderStatus}";
    }

    public static Order? FromFileString(string line)
    {
        var parts = line.Split('|');
        if (parts.Length != 6 || !DateTime.TryParse(parts[2], out var date) || !decimal.TryParse(parts[4], out var total))
        {
            return null;
        }

        var items = new List<OrderItem>();
        if (!string.IsNullOrWhiteSpace(parts[3]))
        {
            foreach (var itemPart in parts[3].Split(',', StringSplitOptions.RemoveEmptyEntries))
            {
                var item = OrderItem.FromCompactString(itemPart);
                if (item != null)
                {
                    items.Add(item);
                }
            }
        }

        return new Order
        {
            OrderId = parts[0],
            CustomerName = parts[1],
            Date = date,
            Items = items,
            TotalAmount = total,
            OrderStatus = parts[5]
        };
    }
}
