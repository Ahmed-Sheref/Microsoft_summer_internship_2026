using ContactManager.Services;

namespace ContactManager.Commands;

// Command to terminate the application
public class ExitCmd : ICommand
{
    public string Title => "Exit";

    // Immediately exits the application with success code
    public Task RunAsync(CancellationToken ct = default)
    {
        Environment.Exit(0);
        return Task.CompletedTask;
    }
}