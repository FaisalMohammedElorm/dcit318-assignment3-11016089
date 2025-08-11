using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

// Marker interface
public interface IInventoryEntity { int Id { get; } }

// Immutable record
public record InventoryItem(int Id, string Name, int Quantity, DateTime DateAdded) : IInventoryEntity;

// Generic logger that saves/loads JSON
public class InventoryLogger<T> where T : IInventoryEntity
{
    private List<T> _log = new();
    private readonly string _filePath;
    public InventoryLogger(string filePath) => _filePath = filePath;

    public void Add(T item) => _log.Add(item);
    public List<T> GetAll() => new List<T>(_log);

    public void SaveToFile()
    {
        try
        {
            var opts = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(_log, opts);
            File.WriteAllText(_filePath, json);
            Console.WriteLine($"Saved {_log.Count} items to {_filePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Save error: {ex.Message}");
        }
    }

    public void LoadFromFile()
    {
        try
        {
            if (!File.Exists(_filePath)) { _log = new List<T>(); return; }
            string json = File.ReadAllText(_filePath);
            var items = JsonSerializer.Deserialize<List<T>>(json);
            _log = items ?? new List<T>();
            Console.WriteLine($"Loaded {_log.Count} items from {_filePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Load error: {ex.Message}");
            _log = new List<T>();
        }
    }
}

public class InventoryApp
{
    private InventoryLogger<InventoryItem> _logger;
    public InventoryApp(string filePath) => _logger = new InventoryLogger<InventoryItem>(filePath);

    public void SeedSampleData()
    {
        _logger.Add(new InventoryItem(1, "Hammer", 10, DateTime.Now));
        _logger.Add(new InventoryItem(2, "Screws Pack", 200, DateTime.Now));
        _logger.Add(new InventoryItem(3, "Paint (1L)", 15, DateTime.Now));
    }

    public void SaveData() => _logger.SaveToFile();
    public void LoadData() => _logger.LoadFromFile();

    public void PrintAllItems()
    {
        var items = _logger.GetAll();
        if (items.Count == 0) Console.WriteLine("No items found.");
        foreach (var it in items)
            Console.WriteLine($"ID: {it.Id}, Name: {it.Name}, Qty: {it.Quantity}, Added: {it.DateAdded}");
    }
}

public class Program
{
    public static void Main()
    {
        // the file the logger will write/read in the exe folder
        string fileName = "inventory_data.json";
        string filePath = Path.Combine(AppContext.BaseDirectory, fileName);

        var app = new InventoryApp(filePath);
        app.SeedSampleData();
        app.SaveData();

        // simulate new session
        var app2 = new InventoryApp(filePath);
        app2.LoadData();
        app2.PrintAllItems();

        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}
