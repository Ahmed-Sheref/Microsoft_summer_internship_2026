using ContactManager.Services;

namespace ContactManager.Commands;

// Command to add a new contact to the system
public class AddCmd : ICommand
{
    private readonly IContactService _svc;
    public string Title => "Add Contact";

    // Initialize with contact service dependency
    public AddCmd(IContactService svc) => _svc = svc;

    // Collect user input and add new contact with validation
    public Task RunAsync(CancellationToken ct = default)
    {
        Console.Write("Name: ");
        var name = Console.ReadLine() ?? "";

        Console.Write("Phone: ");
        var phone = Console.ReadLine() ?? "";

        Console.Write("Email: ");
        var email = Console.ReadLine() ?? "";

        try
        {
            // Attempt to add new contact using contact service
            var c = _svc.Add(name, phone, email);
            Console.WriteLine($"Added. Id={c.Id}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        return Task.CompletedTask;
    }
}