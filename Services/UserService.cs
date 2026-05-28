using RestaurantERP.Helpers;
using RestaurantERP.Models;

namespace RestaurantERP.Services;

public class UserService
{
    private const string FileName = "users.txt";
    private readonly FileHandler _fileHandler;

    public UserService(FileHandler fileHandler)
    {
        _fileHandler = fileHandler;
        _fileHandler.EnsureFileExists(FileName, new[]
        {
            "admin|admin123|Admin",
            "cashier|cash123|Cashier",
            "kitchen|kitchen123|Kitchen"
        });
    }

    public User? Authenticate(string username, string password)
    {
        var users = GetAllUsers();
        return users.FirstOrDefault(u =>
            u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)
            && u.Password == password);
    }

    public List<User> GetAllUsers()
    {
        return _fileHandler.ReadAllLines(FileName)
            .Select(User.FromFileString)
            .Where(user => user != null)
            .Cast<User>()
            .ToList();
    }
}
