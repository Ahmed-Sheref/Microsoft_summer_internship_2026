using ContactManager.Models;

namespace ContactManager.Data;

// Repository interface for contact data persistence
public interface IContactRepo
{
    // Load all contacts from storage
    Task<List<Contact>> LoadAsync(CancellationToken ct = default);
    // Save all contacts to storage
    Task SaveAsync(List<Contact> data, CancellationToken ct = default);
}