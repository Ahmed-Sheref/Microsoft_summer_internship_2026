using ContactManager.Services;

namespace ContactManager.Commands;

// Command to edit an existing contact's information
public class EditCmd : ICommand
{
    private readonly IContactService _svc;
    public string Title => "Edit Contact";

    // Initialize with contact service dependency
    public EditCmd(IContactService svc) => _svc = svc;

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

        Console.WriteLine($"Current: [{c.Id}] {c.Name} | {c.Phone} | {c.Email}");
        Console.WriteLine("Enter new values (leave blank to keep current):");

        Console.Write($"Name [{c.Name}]: ");
        var name = Console.ReadLine();

        Console.Write($"Phone [{c.Phone}]: ");
        var phone = Console.ReadLine();

        Console.Write($"Email [{c.Email}]: ");
        var email = Console.ReadLine();

        // Attempt to update contact with new values
        var success = _svc.Edit(id, name, phone, email);
        
        if (success)
        {
            Console.WriteLine("Updated.");
            // Display updated contact information
            var updated = _svc.Get(id);
            if (updated != null)
                Console.WriteLine($"New: [{updated.Id}] {updated.Name} | {updated.Phone} | {updated.Email}");
        }
        else
        {
            Console.WriteLine("Update failed.");
        }

        return Task.CompletedTask;
    }
}
