namespace RestaurantERP.Models;

public class Bill
{
    public string BillId { get; set; } = string.Empty;
    public string OrderId { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string BillDetails { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }

    public string ToFileString()
    {
        return $"{BillId}|{OrderId}|{Date:yyyy-MM-dd HH:mm:ss}|{BillDetails}|{TotalAmount}";
    }

    public static Bill? FromFileString(string line)
    {
        var parts = line.Split('|');
        if (parts.Length != 5 || !DateTime.TryParse(parts[2], out var date) || !decimal.TryParse(parts[4], out var total))
        {
            return null;
        }

        return new Bill
        {
            BillId = parts[0],
            OrderId = parts[1],
            Date = date,
            BillDetails = parts[3],
            TotalAmount = total
        };
    }
}
