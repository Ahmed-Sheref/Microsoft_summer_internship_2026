using ContactManager.Services;

namespace ContactManager.Commands;

// Command to view detailed information for a single contact
public class ViewCmd : ICommand
{
    private readonly IContactService _svc;
    public string Title => "View Contact";

    // Initialize with contact service dependency
    public ViewCmd(IContactService svc) => _svc = svc;

    // Display detailed contact information by ID
    public Task RunAsync(CancellationToken ct = default)
    {
        Console.Write("Id: ");
        var s = Console.ReadLine();

        if (!int.TryParse(s, out int id))
        {
            Console.WriteLine("Invalid Id.");
            return Task.CompletedTask;
        }

        var c = _svc.Get(id);
        if (c is null)
        {
            Console.WriteLine("Not found.");
            return Task.CompletedTask;
        }

        Console.WriteLine($"Id: {c.Id}");
        Console.WriteLine($"Name: {c.Name}");
        Console.WriteLine($"Phone: {c.Phone}");
        Console.WriteLine($"Email: {c.Email}");
        Console.WriteLine($"CreatedAt: {c.CreatedAt}");

        return Task.CompletedTask;
    }
}