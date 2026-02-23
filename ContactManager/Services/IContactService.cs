using ContactManager.Models;

namespace ContactManager.Services;

// Service interface for contact business logic
public interface IContactService
{
    IReadOnlyList<Contact> All();
    Contact? Get(int id);

    Contact Add(string name, string phone, string email);
    bool Edit(int id, string? name, string? phone, string? email);
    bool Delete(int id);

    List<Contact> Search(string term);
    List<Contact> FilterDomain(string domain);

    Task SaveAsync(CancellationToken ct = default);
}