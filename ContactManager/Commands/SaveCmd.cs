using ContactManager.Services;

namespace ContactManager.Commands;

// Command to manually save contacts to JSON file
public class SaveCmd : ICommand
{
    private readonly IContactService _svc;
    public string Title => "Save";

    // Initialize with contact service dependency
    public SaveCmd(IContactService svc) => _svc = svc;

    // Persist current contacts to storage
    public async Task RunAsync(CancellationToken ct = default)
    {
        // Save all contacts to JSON file
        await _svc.SaveAsync(ct);
        Console.WriteLine("Saved to contacts.json");
    }
}