using System.Text;

namespace RestaurantERP.Helpers;

public class FileHandler
{
    private readonly string _dataFolderPath;

    public FileHandler()
    {
        // Use application folder so WinForms finds Data after build (copied via csproj).
        _dataFolderPath = Path.Combine(AppContext.BaseDirectory, "Data");
        Directory.CreateDirectory(_dataFolderPath);
    }

    public string GetFilePath(string fileName)
    {
        return Path.Combine(_dataFolderPath, fileName);
    }

    public void EnsureFileExists(string fileName, IEnumerable<string>? sampleLines = null)
    {
        var path = GetFilePath(fileName);
        if (File.Exists(path))
        {
            return;
        }

        try
        {
            using var stream = File.Create(path);
            stream.Close();

            if (sampleLines != null && sampleLines.Any())
            {
                File.WriteAllLines(path, sampleLines, Encoding.UTF8);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error creating {fileName}: {ex.Message}");
        }
    }

    public List<string> ReadAllLines(string fileName)
    {
        var path = GetFilePath(fileName);
        try
        {
            if (!File.Exists(path))
            {
                return new List<string>();
            }

            return File.ReadAllLines(path, Encoding.UTF8)
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .ToList();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error reading {fileName}: {ex.Message}");
            return new List<string>();
        }
    }

    public void WriteAllLines(string fileName, IEnumerable<string> lines)
    {
        var path = GetFilePath(fileName);
        try
        {
            File.WriteAllLines(path, lines, Encoding.UTF8);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error writing {fileName}: {ex.Message}");
        }
    }

    public void AppendLine(string fileName, string line)
    {
        var path = GetFilePath(fileName);
        try
        {
            File.AppendAllLines(path, new[] { line }, Encoding.UTF8);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error appending to {fileName}: {ex.Message}");
        }
    }
}
