namespace RestaurantERP.Models;

public class User
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;

    public string ToFileString()
    {
        return $"{Username}|{Password}|{Role}";
    }

    public static User? FromFileString(string line)
    {
        var parts = line.Split('|');
        if (parts.Length != 3)
        {
            return null;
        }

        return new User
        {
            Username = parts[0],
            Password = parts[1],
            Role = parts[2]
        };
    }
}
