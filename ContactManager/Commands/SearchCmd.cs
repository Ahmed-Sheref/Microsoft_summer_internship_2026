using ContactManager.Services;

namespace ContactManager.Commands;

// Command to search contacts by name, phone, or email
public class SearchCmd : ICommand
{
    private readonly IContactService _svc;
    public string Title => "Search";

    // Initialize with contact service dependency
    public SearchCmd(IContactService svc) => _svc = svc;

    // Search across multiple fields and display results
    public Task RunAsync(CancellationToken ct = default)
    {
        Console.Write("Search term: ");
        var term = Console.ReadLine() ?? "";

        // Perform case-insensitive search across all contact fields
        var res = _svc.Search(term);

        if (res.Count == 0)
        {
            Console.WriteLine("No results.");
            return Task.CompletedTask;
        }

        // Display matching contacts with creation timestamp
        foreach (var c in res)
            Console.WriteLine($"[{c.Id}] {c.Name} | {c.Phone} | {c.Email} | {c.CreatedAt}");

        return Task.CompletedTask;
    }
}