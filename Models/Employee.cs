namespace RestaurantERP.Models;

public class Employee
{
    public string EmployeeId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string ContactNumber { get; set; } = string.Empty;
    public decimal Salary { get; set; }

    public string ToFileString()
    {
        return $"{EmployeeId}|{Name}|{Role}|{ContactNumber}|{Salary}";
    }

    public static Employee? FromFileString(string line)
    {
        var parts = line.Split('|');
        if (parts.Length != 5 || !decimal.TryParse(parts[4], out var salary))
        {
            return null;
        }

        return new Employee
        {
            EmployeeId = parts[0],
            Name = parts[1],
            Role = parts[2],
            ContactNumber = parts[3],
            Salary = salary
        };
    }
}
