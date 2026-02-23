using System.Text.Json;
using ContactManager.Models;

namespace ContactManager.Data;

// JSON file implementation of contact repository
public class JsonContactRepo : IContactRepo
{
    private readonly string _path;
    // Configure JSON serializer for readable output
    private readonly JsonSerializerOptions _opt = new() { WriteIndented = true };

    public JsonContactRepo(string path) => _path = path;

    // Load contacts from JSON file with error handling
    public async Task<List<Contact>> LoadAsync(CancellationToken ct = default)
    {
        // Handle missing or empty JSON file gracefully
        if (!File.Exists(_path)) return new();
        var json = await File.ReadAllTextAsync(_path, ct);
        if (string.IsNullOrWhiteSpace(json)) return new();
        return JsonSerializer.Deserialize<List<Contact>>(json, _opt) ?? new();
    }

    // Save contacts to JSON file
    public async Task SaveAsync(List<Contact> data, CancellationToken ct = default)
    {
        var json = JsonSerializer.Serialize(data, _opt);
        await File.WriteAllTextAsync(_path, json, ct);
    }
}