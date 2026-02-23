using ContactManager.Data;
using ContactManager.Services;
using ContactManager.UI;
using ContactManager.Commands;

// Command Pattern Implementation:
// - ICommand interface defines contract
// - Concrete commands encapsulate user actions
// - Menu acts as invoker, ContactService as receiver
// - Enables extensible, testable menu system

// Application entry point - sets up dependency injection and starts menu
var path = Path.Combine(AppContext.BaseDirectory, "contacts.json");

// Initialize repository and load existing data
IContactRepo repo = new JsonContactRepo(path);
var data = await repo.LoadAsync();

// Initialize service with repository and loaded data
IContactService svc = new ContactService(repo, data);

// Display startup information
Console.WriteLine($"Loaded: {svc.All().Count} contacts");
if (svc.All().Count > 0)
{
    // Show first 5 contacts as preview
    foreach (var c in svc.All().OrderBy(x => x.Id).Take(5))
        Console.WriteLine($"[{c.Id}] {c.Name} | {c.Phone} | {c.Email}");
}
Console.WriteLine();

// Configure command registry with all available commands
var cmds = new Dictionary<int, ICommand>
{
    { 1, new AddCmd(svc) },
    { 2, new EditCmd(svc) },
    { 3, new DeleteCmd(svc) },
    { 4, new ViewCmd(svc) },
    { 5, new ListCmd(svc) },
    { 6, new SearchCmd(svc) },
    { 7, new FilterCmd(svc) },
    { 8, new SaveCmd(svc) },
    { 9, new ExitCmd() }
};

// Start the interactive menu system
var menu = new Menu(cmds);
await menu.StartAsync();