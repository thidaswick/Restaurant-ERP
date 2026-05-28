using RestaurantERP.Helpers;
using RestaurantERP.Models;

namespace RestaurantERP.Services;

public class EmployeeService
{
    private const string FileName = "employees.txt";
    private readonly FileHandler _fileHandler;

    public EmployeeService(FileHandler fileHandler)
    {
        _fileHandler = fileHandler;
        _fileHandler.EnsureFileExists(FileName, new[]
        {
            "E001|Arun Kumar|Manager|9123456780|45000",
            "E002|Maya Singh|Cashier|9234567810|25000"
        });
    }

    public List<Employee> GetAll()
    {
        return _fileHandler.ReadAllLines(FileName)
            .Select(Employee.FromFileString)
            .Where(item => item != null)
            .Cast<Employee>()
            .ToList();
    }

    public bool Add(Employee item)
    {
        var items = GetAll();
        if (items.Any(x => x.EmployeeId.Equals(item.EmployeeId, StringComparison.OrdinalIgnoreCase)))
        {
            return false;
        }

        items.Add(item);
        SaveAll(items);
        return true;
    }

    public bool Update(Employee item)
    {
        var items = GetAll();
        var existing = items.FirstOrDefault(x => x.EmployeeId.Equals(item.EmployeeId, StringComparison.OrdinalIgnoreCase));
        if (existing == null)
        {
            return false;
        }

        existing.Name = item.Name;
        existing.Role = item.Role;
        existing.ContactNumber = item.ContactNumber;
        existing.Salary = item.Salary;
        SaveAll(items);
        return true;
    }

    public bool Delete(string id)
    {
        var items = GetAll();
        var removed = items.RemoveAll(x => x.EmployeeId.Equals(id, StringComparison.OrdinalIgnoreCase));
        if (removed == 0)
        {
            return false;
        }

        SaveAll(items);
        return true;
    }

    private void SaveAll(IEnumerable<Employee> items)
    {
        _fileHandler.WriteAllLines(FileName, items.Select(x => x.ToFileString()));
    }
}
