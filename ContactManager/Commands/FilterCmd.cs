using ContactManager.Services;

namespace ContactManager.Commands;

// Command to filter contacts by email domain
public class FilterCmd : ICommand
{
    private readonly IContactService _svc;
    public string Title => "Filter";

    // Initialize with contact service dependency
    public FilterCmd(IContactService svc) => _svc = svc;

    public Task RunAsync(CancellationToken ct = default)
    {
        Console.Write("Email domain (example: gmail.com): ");
        var dom = Console.ReadLine() ?? "";

        var res = _svc.FilterDomain(dom);

        if (res.Count == 0)
        {
            Console.WriteLine("No results.");
            return Task.CompletedTask;
        }

        // Display filtered contacts with timestamps
        foreach (var c in res)
            Console.WriteLine($"[{c.Id}] {c.Name} | {c.Phone} | {c.Email} | {c.CreatedAt}");

        return Task.CompletedTask;
    }
}