using ContactManager.Services;

namespace ContactManager.Commands;

// Command interface for menu operations
public interface ICommand
{
    string Title { get; }
    Task RunAsync(CancellationToken ct = default);
}