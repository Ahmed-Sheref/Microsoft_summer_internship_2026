using ContactManager.Services;

namespace ContactManager.Commands;

// Command to display all contacts in a list format
public class ListCmd : ICommand
{
    private readonly IContactService _svc;
    public string Title => "List Contacts";

    // Initialize with contact service dependency
    public ListCmd(IContactService svc) => _svc = svc;

    public Task RunAsync(CancellationToken ct = default)
    {
        var all = _svc.All();

        if (all.Count == 0)
        {
            Console.WriteLine("No contacts.");
            return Task.CompletedTask;
        }

        foreach (var c in all.OrderBy(x => x.Id))
            Console.WriteLine($"[{c.Id}] {c.Name} | {c.Phone} | {c.Email} | {c.CreatedAt}");

        return Task.CompletedTask;
    }
}