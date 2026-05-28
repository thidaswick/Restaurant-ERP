namespace RestaurantERP.Models;

public class Supplier
{
    public string SupplierId { get; set; } = string.Empty;
    public string SupplierName { get; set; } = string.Empty;
    public string ContactNumber { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;

    public string ToFileString()
    {
        return $"{SupplierId}|{SupplierName}|{ContactNumber}|{Email}|{Address}";
    }

    public static Supplier? FromFileString(string line)
    {
        var parts = line.Split('|');
        if (parts.Length != 5)
        {
            return null;
        }

        return new Supplier
        {
            SupplierId = parts[0],
            SupplierName = parts[1],
            ContactNumber = parts[2],
            Email = parts[3],
            Address = parts[4]
        };
    }
}
