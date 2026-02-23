using ContactManager.Services;

namespace ContactManager.Commands;

// Command to delete a contact with confirmation
public class DeleteCmd : ICommand
{
    private readonly IContactService _svc;
    public string Title => "Delete Contact";

    // Initialize with contact service dependency
    public DeleteCmd(IContactService svc) => _svc = svc;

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

        Console.WriteLine($"Delete: [{c.Id}] {c.Name} ? (y/n): ");
        var ans = (Console.ReadLine() ?? "").Trim().ToLower();

        // Only proceed if user confirms with 'y'
        if (ans != "y")
        {
            Console.WriteLine("Canceled.");
            return Task.CompletedTask;
        }

        var ok = _svc.Delete(id);
        Console.WriteLine(ok ? "Deleted." : "Not found.");
        return Task.CompletedTask;
    }
}