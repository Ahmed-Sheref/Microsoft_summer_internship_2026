using ContactManager.Commands;

namespace ContactManager.UI;

// Interactive menu system for command selection and execution
public class Menu
{
    private readonly Dictionary<int, ICommand> _cmds;

    // Initialize with command registry
    public Menu(Dictionary<int, ICommand> cmds) => _cmds = cmds;

    // Main menu loop - displays options and executes commands
    public async Task StartAsync(CancellationToken ct = default)
    {
        while (true)
        {
            Show();
            Console.Write("Choose: ");
            var s = Console.ReadLine();

            // Validate user input and find command
            if (!int.TryParse(s, out int n) || !_cmds.TryGetValue(n, out var cmd))
            {
                Console.WriteLine("Invalid choice.\n");
                continue;
            }

            // Execute selected command
            await cmd.RunAsync(ct);
            Console.WriteLine();
        }
    }

    // Display menu options with numbered choices
    private void Show()
    {
        Console.WriteLine("====== Contact Manager ======");
        foreach (var x in _cmds.OrderBy(x => x.Key))
            Console.WriteLine($"{x.Key}. {x.Value.Title}");
        Console.WriteLine("=============================");
    }
}